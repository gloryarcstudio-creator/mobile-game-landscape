// Step U1264: picking berries (Core/Berrylife, Runtime/BerryPanel). Every berry that hangs on a bush of the meadow, the sands, the rocks or the snow is a corner of its picture (Core/Sprigs): here they are found again,
// those on the side of whoever stands before the bush, each with its place, its size and its colour. Most of them are ripe; a few are still green and do not come off. One is larger than all others, and a ladybird sits among them.
// Cocoa has pods on its wood instead (Core/FarBushes).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Berrying
    {
        public const int MEADOW = 0, SAND = 1, ROCK = 2, SNOWY = 3, WILD = 4, KINDS = 5, MOST = 46; public const double GREEN = .20, FLIGHT = .55;      // the kinds, and as many berries at most; so many of them are not ripe; seconds until one is in the basket
        public static readonly string[] NAMES = { "Калина", "Облепиха", "Барбарис", "Голубика", "Какао" }, PLACES = { "на лугах и опушках", "на песках", "среди скал", "в снежном краю", "в джунглях" };
        static readonly string[][] WORDS = { new[] { "ягода", "ягоды", "ягод" }, new[] { "плод", "плода", "плодов" } };
        public static string Count(int kind, int n) => n + " " + Chronicle.Plur(n, WORDS[kind == WILD ? 1 : 0][0], WORDS[kind == WILD ? 1 : 0][1], WORDS[kind == WILD ? 1 : 0][2]);

        // St: 0 it hangs, 1 it flies, 2 it lies in the basket, 3 the neighbour's hand goes to it; Tall: so much longer than wide; Nx, Nz: on which side of the bush; Shake: it has been touched and is not ripe
        public sealed class Berry { public double X, Y, Z, R, Tall = 1, Nx, Ny, Nz, T, Shake; public double[] Colour; public bool Ripe = true, Big; public int St, Nth = -1; }

        public readonly int Kind; public readonly List<Berry> All = new List<Berry>(); public int Picked { get; private set; } public int Ripe { get; private set; } public int Left => Ripe - Picked; public bool Whole => Ripe > 0 && Picked >= Ripe; public double[] Lady; public bool Flown; public double LadyT;

        // of the bush's berries those within sight: turn is how the bush stands to whoever looks at it; dice: 0 … 1
        public Berrying(int kind, List<Berry> bush, double turn, Func<double> dice)
        {
            Kind = kind; double c = Math.Cos(turn), s = Math.Sin(turn); var seen = new List<Berry>(); foreach (var b in bush)
            {
                // as Core/M4.RY turns it
                double x = b.X * c + b.Z * s, z = b.Z * c - b.X * s, nx = b.Nx * c + b.Nz * s, nz = b.Nz * c - b.Nx * s; if (nz < (kind == WILD ? -.25 : .12) || b.Y < .055) continue; seen.Add(new Berry { X = x, Y = b.Y, Z = z, R = b.R, Tall = b.Tall, Nx = nx, Ny = b.Ny, Nz = nz, Colour = b.Colour });
            }
            // too many: every so many-th is left out, those that are hard to see first
            while (seen.Count > MOST) { int at = 0; double least = 9; for (int k = 0; k < seen.Count; k++) { double w = seen[k].Nz * .35 + seen[k].Z * 2.2 + .3 * dice(); if (w < least) { least = w; at = k; } } seen.RemoveAt(at); }
            All.AddRange(seen); int green = kind == WILD ? 1 : (int)Math.Round(All.Count * GREEN); for (int n = 0; n < green && All.Count > 3; n++) { var b = All[(int)(dice() * All.Count) % All.Count]; if (b.Ripe) { b.Ripe = false; b.R *= .86; b.Colour = Unripe(b.Colour); } }
            Berry best = null; double most = -1; foreach (var b in All) if (b.Ripe) { Ripe++; double w = b.Nz + dice(); if (w > most && b.Y > .14) { most = w; best = b; } } if (best != null) { best.Big = true; best.R *= kind == WILD ? 1.25 : 1.55; }
            if (kind == MEADOW) foreach (var b in All) { double off = b.Big ? .030 : .018; b.X += b.Nx * off; b.Y += b.Ny * off; b.Z += b.Nz * off; }      // its leaves stand off it, they would cut the berries
            if (kind == ROCK) foreach (var b in All) { double r = Math.Sqrt(b.X * b.X + b.Z * b.Z) + 1e-6, off = .055 * Math.Max(0, 1 - r / .5); b.X += b.X / r * off; b.Z += b.Z / r * off; }      // these hang deep in the leaves
            // the ladybird sits beside one of them, more in front than most
            Berry by = null; most = -1; foreach (var b in All) { double w = b.Nz + .8 * dice(); if (!b.Big && w > most && b.Y > .16) { most = w; by = b; } } if (by != null) Lady = new[] { by.X + by.Nx * by.R * .6, by.Y + by.R * by.Tall + .006, by.Z + by.Nz * by.R * .6 };
        }
        static double[] Unripe(double[] c) { double l = Math.Max(.30, Math.Max(c[0], Math.Max(c[1], c[2]))); return new[] { .34 * l + .10, .48 * l + .12, .070 * l + .02 }; }

        // touched: 1 it comes off, 0 it is still green, −1 nothing is there any more
        public int Take(int k) { if (k < 0 || k >= All.Count) return -1; var b = All[k]; if (b.St != 0 && b.St != 3) return -1; if (!b.Ripe) { if (b.Shake > .2) return -1; b.Shake = 1; return 0; } b.St = 1; b.T = 0; b.Nth = Picked++; return 1; }
        public bool Shoo() { if (Lady == null || Flown) return false; Flown = true; LadyT = 0; return true; }
        public void Update(double dt) { foreach (var b in All) { if (b.St == 1 && (b.T += dt) >= FLIGHT) b.St = 2; if (b.Shake > 0) b.Shake = Math.Max(0, b.Shake - dt * 1.6); } if (Flown) LadyT += dt; }
        public bool Settled { get { foreach (var b in All) if (b.St == 1) return false; return true; } }

        // where the n-th berry lies in the basket: in rounds, the next ones on the first ones. R: the basket's floor is so wide, r: a berry
        public static void Lies(int n, double R, double r, out double x, out double y, out double z)
        {
            double wide = Math.Max(r, R - r); int each = Math.Max(1, (int)(.72 * wide * wide / (r * r) + .5)), layer = n / each, k = n % each; double a = k * 2.399963 + layer * 1.1, d = wide * Math.Sqrt((k + .4) / each); x = Math.Cos(a) * d; z = Math.Sin(a) * d; y = r * (.9 + 1.25 * layer) + r * .25 * Sculpt.Dice(n, 1264) + layer * .25 * r * (1 - d / wide);
        }

        // ---- the berries of a bush
        public static MeshData Grove;      // the bush of the meadow is one of the page's own trees: Runtime/FloraView has read it
        static readonly List<Berry>[] known = new List<Berry>[KINDS];
        public static List<Berry> On(int kind) { if (kind == MEADOW && Grove == null) return null; return known[kind] ??= kind == MEADOW ? Of(BerryBush.Laden(Grove)) : kind == WILD ? LandBushes.Pods() : Of(LandBushes.Make(kind == SAND ? LandBushes.SANDS : kind == ROCK ? LandBushes.ROCKS : LandBushes.SNOW, false)); }
        public static List<Berry> Of(MeshData bush)
        {
            var all = new List<Berry>(); for (int v = 0; v + 3 < bush.n; v++)
            {
                float w = bush.twig[v * 3 + 2]; if (w < Sprigs.BERRY || w >= Sprigs.LONG + 1) continue; bool tall = w >= Sprigs.LONG; double r = w - (tall ? Sprigs.LONG : Sprigs.BERRY);
                all.Add(new Berry { X = bush.pos[v * 3], Y = bush.pos[v * 3 + 1], Z = bush.pos[v * 3 + 2], R = r, Tall = tall ? Sprigs.TALL : 1, Nx = bush.nor[v * 3], Ny = bush.nor[v * 3 + 1], Nz = bush.nor[v * 3 + 2], Colour = new double[] { bush.col[v * 3], bush.col[v * 3 + 1], bush.col[v * 3 + 2] } }); v += 3;
            }
            return all;
        }
        // what grows on this cell; −1: no bush with berries
        public static int At(LandShape land, int c) { if (c < 0 || c >= land.N || land.Obj[c] != Flora.T_BUSH) return -1; switch (LandBushes.At(land, c, true)) { case LandBushes.SANDS: return SAND; case LandBushes.ROCKS: return ROCK; case LandBushes.SNOW: return SNOWY; case LandBushes.JUNGLE: return WILD; default: return MEADOW; } }
    }

    // what has been picked so far: of each kind so many
    public sealed class Berrybook
    {
        public readonly int[] Of = new int[Berrying.KINDS]; public int Bushes;
        public int Found { get { int n = 0; foreach (int k in Of) if (k > 0) n++; return n; } }
        public string Saved => Bushes + ":" + string.Join(".", Of);
        public static Berrybook Read(string s) { var b = new Berrybook(); if (string.IsNullOrEmpty(s)) return b; int at = s.IndexOf(':'); if (at > 0 && int.TryParse(s.Substring(0, at), out int n)) b.Bushes = Math.Max(0, n); var all = s.Substring(at + 1).Split('.'); for (int k = 0; k < all.Length && k < b.Of.Length; k++) if (int.TryParse(all[k], out int q)) b.Of[k] = Math.Max(0, q); return b; }
        // true: this kind is new
        public bool Add(int kind, int n) { bool first = Of[kind] == 0; Of[kind] += n; Bushes++; return first && n > 0; }
    }
}
