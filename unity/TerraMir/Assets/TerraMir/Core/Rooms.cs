// Step U1187: a look into a house. The roof is taken off, the walls towards the camera are cut low (Shaders/Cutaway), and inside is a room with its stove, table and bed, and whoever is at home. This is what the
// room has to know of the house round it: where the walls stand, how high the floor lies, where the windows are; all measured on the model, in the house's own frame: u to its right, w to its front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public sealed class Plan
        {
            public double U0, U1, W0, W1;                     // the outer faces of the walls
            public double Floor, Turn; public string Model;
            public readonly List<double[]> Windows = new List<double[]>();      // which wall (0: right, 1: left, 2: front, 3: back), how far along it, how high its middle over the floor, half its width and height
            public double Wide => U1 - U0; public double Deep => W1 - W0;

            // the room inside, in its own frame: the middle of its floor, half its width and depth, on which side the stove stands (1: right, -1: left), where the door is; Holes: the windows of each wall: from, to, low, high
            public double Cu, Cw, A, B, Door = double.NaN; public int X = 1, Seed; public bool Logs, Small, Round, Class, Show, Tap, Rule, Plays, Tower, Mill, Stars, Bakes, Weaves, Carves, Horses, Irons, Boards, Stores, Tills; public double Gate; public int Stones; public bool Lived => !Round && !Class && !Show && !Tap && !Rule && !Plays && !Tower && !Bakes && !Weaves && !Carves && !Horses && !Irons && !Boards && !Stores && !Tills; public int[] Finds; public Relief Land; public int Coins; public double[] Lime; public int Furn, Cloth, Gifts, Taste, Common; public Claypot Pot; public string Posy; public bool Pic;      // Pic (step U1284): a picture of the player's hangs over the chest
             public Plan With(int furn, int cloth, int gifts = 0) { var p = (Plan)MemberwiseClone(); p.Furn = furn; p.Cloth = cloth; p.Gifts = gifts; return p; } public bool Given(int kind) => (Gifts >> kind & 1) != 0; public Plan Nearer(double by) { var p = (Plan)MemberwiseClone(); p.A -= by; p.B -= by; return p; }      // the same room with walls that much nearer: what hangs on logs hangs before them
            // how high a wall stays when it stands before the camera: under the sills of its windows
            public double Low(int side) { if (Irons && side == 2) return .008; double low = Boards ? .096 : Stores || Tills ? .100 : Tap ? .092 : Show || Plays ? .112 : .135; if (Round) return low; foreach (var h in Holes[side]) low = Math.Min(low, h[2] - (Boards ? .042 : Carves ? .026 : .014)); return Math.Max(.07, low); }
            public readonly List<double[]>[] Holes = { new List<double[]>(), new List<double[]>(), new List<double[]>(), new List<double[]>() };
        }
        // how high the walls are within, how thick, half the stove's width
        public const double TALL = .64, THICK = .042, STOVE = .155, SMALL = .36, SKIN = .016;      // SKIN (step U1225): what the house's own model has so near behind the wall of a room, or stands out of it, is cut away as well
        static readonly double[][] LIMES = { new[] { .800, .735, .600 }, new[] { .690, .770, .740 }, new[] { .830, .640, .400 }, new[] { .800, .620, .560 } };

        public static Action<string> Hits;      // for the stand
        static readonly double[] ALONG = { -.36, -.27, -.18, -.09, 0, .09, .18, .27, .36 }, LEVELS = { .50, .56, .62 };

        // walls: the model's triangles round its origin (OwnHouse.Walls)
        public static Plan Measure(OwnHouse h, string model)
        {
            if (model == SCHOOL) return Hall(); if (model == MUSEUM) return Showroom(); if (model == HOSTEL) return Taproom(); if (model == COUNCIL) return Council(); if (model == ASSEMBLY) return Assembly(); if (model == BEACON) return Tower(0); if (model == WINDMILL) return Grist(0); if (model == SKYHOUSE) return Starry(); if (model == HORSEBARN) return Barnroom(); if (model == IRONWORKS) return Smithhall(); if (model == SAWMILL || model == SAWMILL + "2") return Sawhall(model); if (model == STOREHOUSE || model == STOREHOUSE + "2") return Goodsroom(model); if (model == BANKHOUSE) return Tillroom(model); var p = new Plan { Turn = h.Turn, Model = model, Bakes = model == BAKERY, Weaves = model == WEAVERY, Carves = model == JOINERS }; double Wall(int side)      // from without towards the middle: most of the rays end on the wall, some on a post, a shutter or a lamp
            {
                var far = new List<double>(); double nu = side == 0 ? 1 : side == 1 ? -1 : 0, nw = side == 2 ? 1 : side == 3 ? -1 : 0; var n = h.At(nu, nw);
                foreach (double y in LEVELS) foreach (double a in ALONG) { var o = h.At(nu * 1.9 + (nu == 0 ? a : 0), nw * 1.9 + (nw == 0 ? a : 0)); double d = SwallowNest.Ray(h.Walls, o[0], y, o[1], -n[0], 0, -n[1], 1.8); if (d >= 0) far.Add(1.9 - d); }
                if (Hits != null) { far.Sort(); Hits(side + ": " + string.Join(" ", far.ConvertAll(q => q.ToString("0.000")))); }
                if (far.Count == 0) return .6; far.Sort(); double best = far[far.Count / 2]; int most = 0; foreach (double at in far) { int c = 0; foreach (double q in far) if (Math.Abs(q - at) < .012) c++; if (c > most) { most = c; best = at; } } return best;
            }
            p.U1 = Wall(0); p.U0 = -Wall(1); p.W1 = Wall(2); p.W0 = -Wall(3); double deck = 0; for (double w = p.W1 + .06; w < p.W1 + .22; w += .04) { var q = h.At(0, w); deck = Math.Max(deck, h.Floor(q[0], q[1])); } p.Floor = p.Carves ? .062 : p.Bakes || p.Weaves ? .100 : Math.Max(.05, deck); if (HutWindows.Is(model)) return Hut(model, p.Floor);
            if (p.Bakes || p.Weaves || p.Carves) p.Door = p.Carves ? JOINDOOR : BREADDOOR;      // step U1198: the workshops' doors are where they are seen from without
            if (p.Carves) { var k = Joinhouse(); p.U0 = k.U0; p.U1 = k.U1; p.W0 = k.W0; p.W1 = k.W1; p.Windows.AddRange(k.Windows); }
            foreach (var g in h.Panes)
            {
                double c = Math.Cos(p.Turn), s = Math.Sin(p.Turn), u = g[0] * c - g[2] * s, w = g[0] * s + g[2] * c, nu = g[3] * c - g[4] * s, nw = g[3] * s + g[4] * c; int side = Math.Abs(nu) > Math.Abs(nw) ? nu > 0 ? 0 : 1 : nw > 0 ? 2 : 3; p.Windows.Add(new[] { side, side < 2 ? w : u, g[1] - p.Floor, g[5], g[6] });
            }
            Lay(p);
            // step U1225: a fifth number for a window: how far behind the wall's face (under 0) what the house's own model has there begins, its glass or its boards
            for (int side = 0; side < 4; side++) for (int k = 0; k < p.Holes[side].Count; k++)
            {
                var q = p.Holes[side][k]; double near = -THICK, nu = side == 0 ? 1 : side == 1 ? -1 : 0, nw = side == 2 ? 1 : side == 3 ? -1 : 0; var n = h.At(nu, nw); foreach (double a in new[] { .25, .75 }) foreach (double y in new[] { .3, .8 })
                {
                    double s = q[0] + (q[1] - q[0]) * a, at = (side < 2 ? p.A : p.B) + SKIN; var o = h.At(p.Cu + (side < 2 ? nu * at : s), p.Cw + (side < 2 ? s : nw * at)); double d = SwallowNest.Ray(h.Walls, o[0], p.Floor + q[2] + (q[3] - q[2]) * y, o[1], n[0], 0, n[1], THICK - SKIN); if (d >= 0) near = Math.Max(near, -SKIN - d);
                }
                p.Holes[side][k] = new[] { q[0], q[1], q[2], q[3], near };
            }
            return p;
        }

        // what stands before the house and is higher than so much over the floor, the posts of its porch: for each triangle whether it belongs to such a piece. xyz: the corners in the model's own space
        public static bool[] Posts(float[] xyz, int[] tri, Plan p, double high)
        {
            if (p.Mill) return new bool[tri.Length / 3];
            if (p.Stars)      // step U1217: the lids of the page's drum and cornice lie across the room under the dome
            {
                var lid = new bool[tri.Length / 3]; for (int t = 0; t < lid.Length; t++) { double y0 = 9, y1 = -9, mid = 9; for (int k = 0; k < 3; k++) { int v = tri[t * 3 + k] * 3; y0 = Math.Min(y0, xyz[v + 1]); y1 = Math.Max(y1, xyz[v + 1]); mid = Math.Min(mid, TerraMath.JsHypot(xyz[v], xyz[v + 2])); } lid[t] = y1 - y0 < .004 && y0 > .80 && y1 < 1.15 && mid < .55; } return lid;
            }
            int n = xyz.Length / 3; var root = new int[n]; var seen = new Dictionary<(int, int, int), int>(); for (int k = 0; k < n; k++) { root[k] = k; var key = ((int)Math.Round(xyz[k * 3] * 2000), (int)Math.Round(xyz[k * 3 + 1] * 2000), (int)Math.Round(xyz[k * 3 + 2] * 2000)); if (seen.TryGetValue(key, out int same)) root[k] = same; else seen[key] = k; }
            int Root(int k) { while (root[k] != k) k = root[k] = root[root[k]]; return k; } for (int t = 0; t + 2 < tri.Length; t += 3) { int a = Root(tri[t]), b = Root(tri[t + 1]), c = Root(tri[t + 2]); root[b] = a; root[Root(c)] = a; }
            var top = new double[n]; var near = new bool[n]; var off = new bool[n]; var foot = new double[n]; var back = new double[n]; var left = new double[n]; Array.Fill(foot, 1e9); Array.Fill(back, 1e9); Array.Fill(left, 1e9); for (int k = 0; k < n; k++) top[k] = -1e9; double cs = Math.Cos(p.Turn), sn = Math.Sin(p.Turn);
            for (int k = 0; k < n; k++) { int r = Root(k); double x = xyz[k * 3], z = xyz[k * 3 + 2], u = x * cs - z * sn, w = x * sn + z * cs; top[r] = Math.Max(top[r], xyz[k * 3 + 1] - p.Floor); if (p.Class && u < YARD || p.Tap && w > p.W1 + YARDFAR || p.Horses && w > p.W1 + BARNYARD || p.Irons && w > p.W1 + SMITHYARD || p.Boards && w > p.W1 + SAWYARD) near[r] = true; if (p.Bakes) { if (w > p.W1 + BREADYARD) near[r] = true; if (u > p.U1 + OUTDOME) off[r] = true; } if (p.Weaves) { if (u > p.U1 + OUTLOOM || w > p.W1 + .25 && u > (p.U0 + p.U1) / 2 + .35) off[r] = true; else if (w > p.W1 + WOOLYARD) near[r] = true; } if (p.Horses && Leaf(xyz[k * 3 + 1] - p.Floor, u - (p.U0 + p.U1) / 2, w - p.W1)) off[r] = true; if (p.Carves && (w > p.W1 + TIMBERYARD || u > p.U1 + .16)) near[r] = true; back[r] = Math.Min(back[r], w); if (p.Stores || p.Tills) left[r] = Math.Min(left[r], u); foot[r] = Math.Min(foot[r], xyz[k * 3 + 1] - p.Floor);      // (the bench of the school's yard stays, and the table before the bakery; its dome goes)
                if (p.Tower) { near[r] |= w < (u * u + w * w > .46 * .46 ? -.15 : LIGHTCUT); continue; }      // (what leans at the wall that is cut away goes with it)
                if (p.Plays && (w > p.W1 + PORCHFAR || Math.Abs(u) > 1.56)) near[r] = true;      // (its porch goes with the front, the square before it stays)
                if (u > p.U0 - .06 && u < p.U1 + .06 && w > p.W0 - .06 && w < p.W1 + (p.Plays && Math.Abs(u) < .60 ? -.02 : .06)) near[r] = true; }
            var post = new bool[tri.Length / 3]; for (int t = 0; t < post.Length; t++) { int r = Root(tri[t * 3]); post[t] = !near[r] && top[r] > high || p.Boards && (top[r] > .10 && back[r] > p.W1 - .04 && back[r] < p.W1 + .05 || top[r] > .5 && foot[r] < .05 && back[r] < p.W0 + .06) || off[r] || p.Stores && Outstore(foot[r], left[r], back[r], p) || p.Tills && Outbank(foot[r], left[r], back[r], top[r], p) || p.Bakes && foot[r] > .56 || (p.Horses || p.Boards) && foot[r] > .44 || p.Irons && (foot[r] > .44 || top[r] > .12 && back[r] > p.W1 - .10 && back[r] < p.W1 + .05) || (p.Weaves || p.Carves) && (foot[r] > .44 || foot[r] > .12 && back[r] > p.W1 - .02); }      // (what is left of the weaver's and the joiner's roof, and the sign on its bracket; the bright box within the sawmill's logs)
            // (the page's tower is made of closed drums: their lids lay in the watch room, and one closed the roof from below)
            if (p.Tower) for (int t = 0; t < post.Length; t++) { double lo = 9, hi = -9, far = 0; for (int q = 0; q < 3; q++) { int k = tri[t * 3 + q] * 3; double y = xyz[k + 1] - p.Floor; lo = Math.Min(lo, y); hi = Math.Max(hi, y); far = Math.Max(far, TerraMath.JsHypot(xyz[k], xyz[k + 2])); } post[t] |= hi - lo < .003 && far < Lightskin(lo) + .02 && lo > .05 && lo < LIGHTDECK - .02 || hi - lo < .003 && Math.Abs(lo - LIGHTEAVES) < .01 && far < LIGHTWIDE + .02; }
            return post;
        }

        // the measures of a house of the island as they were found, for the tests and for the viewer of models
        public static Plan Sample(string model)
        {
            if (model == SCHOOL) return Hall(); if (model == MUSEUM) return Showroom(); if (model == HOSTEL) return Taproom(); if (model == COUNCIL) return Council(); if (model == ASSEMBLY) return Assembly(); if (model == BEACON) return Tower(0); if (model == WINDMILL) return Grist(0); if (model == SKYHOUSE) return Starry(); if (model == HORSEBARN) return Barnroom(); if (model == IRONWORKS) return Smithhall(); if (model == SAWMILL || model == SAWMILL + "2") return Sawhall(model); if (model == STOREHOUSE || model == STOREHOUSE + "2") return Goodsroom(model); if (model == BANKHOUSE) return Tillroom(model); if (model == BAKERY) return Ovenroom(); if (model == WEAVERY) return Loomhouse(); if (model == JOINERS) return Joinhouse(); if (HutWindows.Is(model)) return Hut(model, .190);
            var p = new Plan { Model = model, Turn = Flues.Turn(model), Floor = .085, U0 = -.603, U1 = .564, W0 = -.574, W1 = .367 }; if (model.Contains("snow")) { p.U0 = -.536; p.U1 = .536; p.W0 = -.658; p.W1 = .398; p.Floor = .110; }
            foreach (var w in new[] { new[] { 2, -.31, .39, .10, .12 }, new[] { 1, -.24, .35, .11, .12 }, new[] { 0, -.24, .35, .11, .12 }, new[] { 3, .23, .35, .11, .12 }, new[] { 3, -.28, .35, .11, .12 } }) p.Windows.Add(w); Lay(p); return p;
        }

        // the room within the walls
        static void Lay(Plan p)
        {
            p.Cu = (p.U0 + p.U1) / 2; p.Cw = (p.W0 + p.W1) / 2; p.A = p.Wide / 2 - THICK; p.B = p.Deep / 2 - THICK; p.Small = p.B < SMALL; p.Seed = 0; foreach (char c in p.Model) p.Seed = (p.Seed * 31 + c) % 9973; p.Logs = p.Model.Contains("forest") || p.Model.Contains("snow"); p.Lime = LIMES[p.Seed % LIMES.Length];
            var flue = Flues.Top(p.Model); if (flue != null) p.X = flue[0] * Math.Cos(p.Turn) - flue[2] * Math.Sin(p.Turn) < 0 ? -1 : 1;
            foreach (var w in p.Windows)
            {
                int side = (int)w[0]; double half = side < 2 ? p.B : p.A, s = w[1] - (side < 2 ? p.Cw : p.Cu); var h = new[] { s - w[3], s + w[3], w[2] - w[4], w[2] + w[4] }; if (h[3] > TALL - .05 || h[2] < (p.Carves ? .10 : .15) || h[0] < -half + .05 || h[1] > half - .05) continue;
                if (p.Lived) if (side == 3 && (p.X > 0 ? h[1] > p.A - 2 * STOVE - .03 : h[0] < -p.A + 2 * STOVE + .03) || side == (p.X > 0 ? 0 : 1) && h[0] < -p.B + 2 * STOVE + .01) continue;      // the stove stands before that one
                p.Holes[side].Add(h);
            }
            foreach (var L in p.Holes) L.Sort((a, b) => a[0].CompareTo(b[0]));
            for (double d = 0; d < p.A && double.IsNaN(p.Door); d += .02) foreach (int e in new[] { 1, -1 }) { double at = .10 + d * e; if (Math.Abs(at) < p.A - .13 && !p.Holes[2].Exists(h => at + .15 > h[0] && at - .15 < h[1])) { p.Door = at; break; } }
        }
    }
}
