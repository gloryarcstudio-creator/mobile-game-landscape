// The cats by the houses (step U146), the prototype's updateCats: one cat for each of the first six finished houses (homeOut
// every 2.5 s: a cat keeps its house while it stands, the others take one with room). A cat sits in front of its house (or,
// less often, beside it) on free level ground, now and then turning a little or strolling (.5 a second) to another spot
// there, its tail curled round and swishing while it sits and held up while it walks. Six coats (CAT_COL). Step U523: a cat
// can hunt a butterfly (h.hunt, ctHunt: Core/CatButterfly through the Hunting hook) and play with a ball of yarn (Core/Knitter). Mood
// only: not saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cat
    {
        public Building B;
        public double X, Z, Tx, Tz, Wait, Rot, Trn, Ph, Grow;
        public bool Ok;
        public int Col;                       // h.col: its coat, CAT_COL[k]
        public double Y;                      // this frame's bob
        public bool Walk;                     // walking this frame (the tail held up)
        public CbHunt Hunt;                   // h.hunt: hunting the butterfly (step U523)
        public bool Yarn;                     // h.yarn: playing with the ball of yarn (step U592)
        public double[] Ht;                   // this frame's hunting pose: lift, pitch, height, tail x, tail y, turn (null: none)
    }

    public sealed class Cats
    {
        public const int N = 6;               // CAT_N
        public const double SCALE = 1.25;
        public static readonly int[] COL = { 0xe39a4c, 0x8f9196, 0x3b3735, 0xf3efe6, 0xa9784f, 0xd9c3a0 };
        public readonly List<Cat> List = new List<Cat>();
        public Func<int, bool> Busy;          // op.cells of an earth stroke (the cells being dug)
        public Func<double> Rand;             // Math.random
        public Func<Cat, double, double, double[]> Hunting;   // ctHunt(h, dt, t) (step U523)
        public Func<Cat, double, double, double[]> Playing;   // ctYarn(h, dt, t) (step U592)
        public int Shown;                     // catMesh.count
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        public double CatT;                   // catT: seconds to the next look for homes

        public Cats(LandShape land, Lands lands, Construction sites, int seed = 146)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) List.Add(new Cat { Ph = k * 2.7, Col = k });
        }

        // catLand(c, b): free level ground (flowers allowed) on the house's level (the seasonal piece by the hall, decC, is not ported)
        public bool Land(int c, Building b)
        {
            int k = land.Obj[c];
            return land.Heights[c] >= 2 && land.Heights[c] == land.Heights[land.Idx(b.I, b.J)] && land.Bld[c] == 0 && !lands.Hidden(c) && land.BridgeAt[c] == 0
                   && land.StairCell[c] == 0 && (k == 0 || k == 10) && !(Busy != null && Busy(c));
        }

        // catSpot(b): twelve tries in front of the house (.7) or beside it
        public bool Spot(Building b, out double px, out double pz)
        {
            int tries = land.Tries(12); for (int n = 0; n < tries; n++)
            {
                bool front = Rand() < .7;
                double x = front ? b.I - .5 + Rand() * 3 : (Rand() < .5 ? b.I - 1 : b.I + 2) + Rand();
                double z = front ? b.J + 2 + Rand() * .9 : b.J + Rand() * 2.9;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j) || !Land(land.Idx(i, j), b)) continue; if (n < tries - Kerbs.LAST && land.Planted(land.Idx(i, j))) continue;
                px = TerraMath.Clamp(x, i + .2, i + .8); pz = TerraMath.Clamp(z, j + .2, j + .8);
                return true;
            }
            px = pz = 0;
            return false;
        }

        // homeOut(list, cap 1, cats)
        void HomeOut(List<Building> list)
        {
            var n = new Dictionary<Building, int>();
            foreach (var h in List)
            {
                if (h.B == null) continue;
                n.TryGetValue(h.B, out int m);
                if (list.Contains(h.B) && m < 1) n[h.B] = m + 1;
                else { h.B = null; h.Ok = false; }
            }
            foreach (var h in List)
            {
                if (h.B != null) continue;
                var b = list.Find(x => (n.TryGetValue(x, out int m) ? m : 0) < 1);
                if (b != null) { h.B = b; h.Ok = false; n[b] = (n.TryGetValue(b, out int m2) ? m2 : 0) + 1; }
            }
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        public static void TurnTo(Cat h, double dx, double dz, double k)
        {
            double da = Math.Atan2(dx, dz) - h.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            h.Rot += da * Math.Min(1, k);
        }

        // updateCats(dt, t)
        public void Update(double dt, double t)
        {
            if ((CatT -= dt) <= 0)
            {
                CatT = 2.5;
                var houses = sites.List.FindAll(b => b.T == "house" && b.Done && !lands.Hidden(land.Idx(b.I, b.J)));
                if (houses.Count > N) houses.RemoveRange(N, houses.Count - N);
                HomeOut(houses);
            }
            int shown = 0;
            foreach (var h in List)
            {
                if (h.B == null) continue;
                if (!h.Ok || !Land(CellAt(h.X, h.Z), h.B))
                {
                    if (!Spot(h.B, out double px, out double pz)) { h.Ok = false; continue; }
                    h.X = h.Tx = px; h.Z = h.Tz = pz; h.Ok = true; h.Grow = 0; h.Wait = 2 + Rand() * 8; h.Rot = (Rand() - .5) * 2.4;
                }
                double[] ht = h.Hunt != null && Hunting != null ? Hunting(h, dt, t) : h.Yarn && Playing != null ? Playing(h, dt, t) : null;
                h.Ht = ht;
                double dx = h.Tx - h.X, dz = h.Tz - h.Z, d = Math.Sqrt(dx * dx + dz * dz), bob = 0;
                bool walk = ht == null && d >= .03;
                if (ht != null) bob = ht[0];
                else if (!walk)
                {
                    if ((h.Wait -= dt) <= 0)
                    {
                        double qx = 0, qz = 0;
                        bool p = Rand() < .45 && Spot(h.B, out qx, out qz);
                        if (p && Math.Sqrt((qx - h.X) * (qx - h.X) + (qz - h.Z) * (qz - h.Z)) < 2.6 && Land(CellAt((h.X + qx) / 2, (h.Z + qz) / 2), h.B)) { h.Tx = qx; h.Tz = qz; }
                        else h.Trn = (Rand() - .5) * 1.6;
                        h.Wait = 5 + Rand() * 10;
                    }
                    if (h.Trn != 0) { double st = Math.Sign(h.Trn) * Math.Min(Math.Abs(h.Trn), dt * 1.5); h.Rot += st; h.Trn -= st; }
                }
                else
                {
                    double sp = Math.Min(d, .5 * dt);
                    h.X += dx / d * sp; h.Z += dz / d * sp; TurnTo(h, dx, dz, dt * 7);
                    bob = Math.Abs(Math.Sin(t * 10 + h.Ph)) * .008;
                }
                h.Grow = Math.Min(1, h.Grow + dt * 1.5);
                h.Y = bob; h.Walk = walk; shown++;
            }
            Shown = shown;
        }

        // where the prototype places a cat: on the ground (wobbled like the rest) plus this frame's bob
        public void Pose(Cat h, out double x, out double y, out double z)
        {
            x = h.X + TerraMath.Wdx(h.X, h.Z); y = land.StandY(h.X, h.Z) + h.Y; z = h.Z + TerraMath.Wdz(h.X, h.Z);
        }

        public static double Size(Cat h) => Math.Max(.01, h.Grow) * SCALE;

        // tailD's rotation (x, y) on the body at (0, .075, -.11): up while walking, curled and swishing while sitting
        public static void Tail(Cat h, double t, out double rx, out double ry)
        {
            if (h.Ht != null) { rx = h.Ht[3]; ry = h.Ht[4]; }
            else if (h.Walk) { rx = 1.05; ry = Math.Sin(t * 4 + h.Ph) * .15; }
            else { rx = -.35; ry = .7 + Math.Sin(t * 1.6 + h.Ph) * .45; }
        }
    }
}
