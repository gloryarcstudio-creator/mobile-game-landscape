// Step U942: the animals of the page's other looks of the valley. There a key turns the whole valley into snow, sands, rocks or a jungle, and with it come reindeer, camels, marmots; the game keeps the summer
// valley, so none of them was ever here. But Glory's map has all these lands at once (LandSurface.BayRegion): a snowy valley in the west of the Big island, snow on the Mountain, warm sands, rocks. An animal
// that lives in one of them has a few homes there, the widest open places, and is at the one nearest to the view; it goes about round its home. Nothing is saved, no resident is called.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class Dweller : WildScene
    {
        public const byte SAND = 1, JUNGLE = 2, ROCK = 3, SNOW = 4;      // LandShape.Climate
        const double AGAIN = 20;                                          // seconds: how often it is asked whether the land has changed
        public readonly byte Look; readonly int most; readonly double apart, key; readonly int open;
        public readonly List<int> Homes = new List<int>(); double age = 1e9;
        public int Home = -1; protected double Hx, Hz;                    // the cell of the home it is at, and its middle
        public Dweller[] Beside = new Dweller[0];                         // whose homes it keeps away from
        public double Mx, Mz;                                             // the middle of the herd now
        protected virtual bool Fits(int c) => true;                       // is it a home for them, though there is room enough

        // so many homes at most, so far from each other; open: of the 25 cells round one so many are free
        protected Dweller(LandShape land, Lands lands, Construction sites, Folk folk, int seed, byte look, int most, double apart, int open = 19) : base(land, lands, sites, folk, seed, 0)
        {
            Look = look; this.most = most; this.apart = apart; this.open = open; key = seed; late = 9 * Sculpt.Dice(seed, 3);
        }

        protected override bool Mine(int c) => land.Climate != null && land.Climate[c] == Look;
        // The high rocks (step U950): the Bird Island is of rock too, but it belongs to its gulls, frigatebirds and iguanas, who sit on every ledge of it; and the Mountain is a rock under its snow
        protected const byte MOUNTAIN = 2, BIRDS = 6;                               // LandShape.Region
        protected bool Bare(int c) => land.Climate != null && land.Climate[c] == ROCK && land.Region[c] != BIRDS;
        protected bool High(int c) => Bare(c) || land.Climate != null && land.Climate[c] == SNOW && land.Region[c] == MOUNTAIN;

        // every place that could be a home, and how good it is
        protected virtual List<(double good, int cell)> Found()
        {
            var all = new List<(double good, int cell)>();
            for (int c = 0; c < land.N; c++)
            {
                if (!Life(c)) continue; int i = c % land.W, j = c / land.W, free = 0, even = 0;
                for (int y = j - 2; y <= j + 2; y++) for (int x = i - 2; x <= i + 2; x++) if (land.Inb(x, y) && Life(land.Idx(x, y)) && Step(land.Idx(x, y), c)) { free++; if (land.Heights[land.Idx(x, y)] == land.Heights[c]) even++; }
                if (free >= open) all.Add((Math.Min(free, 23) + .5 * even + 5 * Sculpt.Dice(c, key), c));
            }
            return all;
        }
        protected virtual bool Stands(int home) => Life(home);            // is it still a home for them
        public virtual void Settle()
        {
            Homes.Clear(); age = 0; if (land.Climate == null) return; var all = Found();
            all.Sort((a, b) => a.good != b.good ? b.good.CompareTo(a.good) : a.cell.CompareTo(b.cell));
            foreach (var (_, c) in all) { if (Homes.Count >= most) break; if (Homes.TrueForAll(h => Away(h, c) >= apart) && Array.TrueForAll(Beside, d => d.Homes.TrueForAll(h => Away(h, c) >= (d is Convoy ? 7 : 9))) && Fits(c)) Homes.Add(c); }
        }
        // Step U955: the whole land was looked over every twenty seconds by all of these scenes in one frame, and the picture stood still for a moment. Now only when something was built, laid, dug or opened, or when one
        // of the homes is a home no more; and each asks at a time of its own
        readonly double late; long seen = -1;
        long Stamp() { unchecked { long h = land.SetVersion; h = h * 31 + sites.Version; h = h * 31 + land.BridgeVersion; h = h * 31 + land.StairVersion; h = h * 31 + land.LaneVersion; h = h * 31 + (sites.Works?.Version ?? 0); return h * 31 + lands.VisibilityMask(); } }
        bool Other() { long now = Stamp(); if (now == seen && Homes.Count > 0 && Homes.TrueForAll(Stands)) return false; seen = now; return true; }
        protected double Away(int a, int b) => Hyp(a % land.W - b % land.W, a / land.W - b / land.W);

        // Is it time to show them, with the view within so far of their home and the camera so near? Where another home is much nearer they leave the one they are at and come to that one
        protected bool Here(double dt, double far, double dist, double dusk)
        {
            age += dt; if (land.Climate == null || EveNow >= dusk || Wet > .4 || CamDist() >= dist) return false;
            if (age > AGAIN && (Fade < .02 || Home < 0 || !Stands(Home))) { if (Other()) { Settle(); if (Home >= 0 && !Homes.Contains(Home)) Move(-1); } age = -late; }
            int best = -1; double near = far; foreach (int h in Homes) { double d = Hyp(h % land.W + .5 - CamX(), h / land.W + .5 - CamZ()) - (h == Home ? 8 : 0); if (d < near) { near = d; best = h; } }
            if (best == Home) return best >= 0; if (Fade < .02 || Home < 0) { Move(best); return best >= 0; } return false;
        }
        // they went to another of their homes by themselves
        protected void Moved(int home) { Home = home; Mx = Hx = home % land.W + .5; Mz = Hz = home / land.W + .5; }
        void Move(int home) { Home = home; if (home >= 0) { Mx = Hx = home % land.W + .5; Mz = Hz = home / land.W + .5; } Gone(); }
        protected abstract void Gone();                                   // whoever was there is let go: they come anew

        // a place to stand that far from x, z, within `round` of the home, with a clear way from there, and so far from those who stand already
        protected bool Place(double x, double z, double least, double far, double round, Func<double, double, bool> free, out double px, out double pz)
        {
            for (int n = 0; n < 16; n++)
            {
                double a = Rand() * 2 * Math.PI, r = least + Rand() * (far - least); px = x + Math.Sin(a) * r; pz = z + Math.Cos(a) * r;
                if (Hyp(px - Hx, pz - Hz) <= round && land.Inb((int)Math.Floor(px), (int)Math.Floor(pz)) && Life(CellAt(px, pz)) && (free == null || free(px, pz)) && Straight(x, z, px, pz)) return true;
            }
            px = x; pz = z; return false;
        }

        // one that walks on four legs: where it is and looks, where it goes, how far it is in its step and how much its legs swing
        public class Walker
        {
            public double X, Z, Y = -1, A, Tx, Tz, T, Ph, Size = 1, Go, Turn, Down; public bool Walks;
            public void To(double x, double z) { Tx = x; Tz = z; Walks = true; }
        }
        // It turns first and goes then, so fast (cells a second), and its legs are so long; false once it is there or can go no further
        protected bool March(Walker w, double dt, double pace, double leg)
        {
            double dx = w.Tx - w.X, dz = w.Tz - w.Z, d = Hyp(dx, dz), on = 0;
            if (w.Walks && d < .04) w.Walks = false;
            if (w.Walks)
            {
                double da = Swing(Math.Atan2(dx, dz) - w.A); w.A += da * Math.Min(1, dt * 3.2); on = Math.Min(d, pace * dt * Math.Max(0, Math.Min(1, 1.35 - Math.Abs(da))));
                double nx = w.X + dx / d * on, nz = w.Z + dz / d * on; int c = CellAt(nx, nz), was = CellAt(w.X, w.Z); if (c == was || Life(c) && Step(c, was)) { w.X = nx; w.Z = nz; } else { w.Walks = false; on = 0; }
            }
            double go = w.Walks && dt > 0 && pace > 0 ? Math.Min(1, on / dt / pace * 1.2) : 0; w.Go += (go - w.Go) * Math.Min(1, dt * 5); w.Turn += on * Math.PI / (.78 * leg * w.Size); if (w.Turn > 2 * Math.PI) w.Turn -= 2 * Math.PI;
            double y = land.StandY(w.X, w.Z); w.Y = w.Y < 0 ? y : w.Y + (y - w.Y) * Math.Min(1, dt * 7); return w.Walks;
        }
        // how its k-th leg stands (0, 1: the fore legs, 2, 3: the hind ones; left and right): two that lie across from each other swing together, a hind one a little later
        protected static double Leg(Walker w, int k) => Math.Sin(w.Turn + (k == 0 || k == 3 ? 0 : Math.PI) - (k > 1 ? .5 : 0)) * .40 * w.Go;
        protected double Fell(Walker w) => w.Y - land.StandY(w.X, w.Z);       // it comes down a ledge softly
    }
}
