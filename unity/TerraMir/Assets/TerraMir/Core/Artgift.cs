// Step U1284: a picture of the player's (Core/Artbook) as a present. It hangs in a house where the small picture of a ship hung before, over the painted chest. When it has just been brought it stands on the chest, leaning on the wall; somebody of
// the household lifts it up, it swings on its nail a little, all of them stand before it. Later one or another stops there. Here: where it hangs, its frame, what they do; the painted part is drawn by Runtime/Arthang.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        // on which wall, how far along it, how high its middle; half the width and the height of the frame; Off: how far before the wall (logs are round); Out: how wide the frame and the white edge are
        public sealed class Picwall { public int Side; public double S, Y, Half, High, Off; public double Wide1 => Half - PICEDGE; public double High1 => High - PICEDGE; }
        public const double PICEDGE = .0205, PICMID = .442, PICFOOT = .1521; static readonly double[] PICSIZES = { .122, .108, .095, .083 };
        // null: there is no room for one
        public static Picwall Picplace(Plan p)
        {
            if (p == null || !p.Lived || p.Small) return null; int side = p.X > 0 ? 0 : 1; var hung = p.Cloth > 1 ? Herds.Hungspot(p) : null; foreach (double hs in PICSIZES)
            {
                double half = p.B - hs - .03; for (double d = 0; d < .17; d += .01) foreach (int e in new[] { 1, -1 })
                {
                    double s = ChestW(p) + d * e; if (Math.Abs(s) > half || s - hs < -p.B + STOVE * 2 + .02 || p.Holes[side].Exists(h => s + hs > h[0] - .045 && s - hs < h[1] + .045) || hung is (int on, double at) && on == side && Math.Abs(at - s) < hs + Herds.HUNGWIDE + .02) continue;
                    return new Picwall { Side = side, S = s, Y = PICMID, Half = hs, High = (hs - PICEDGE) * Sketch.HIGH / Sketch.WIDE + PICEDGE, Off = p.Logs ? .024 : 0 };
                }
            }
            return null;
        }
        // the middle of the picture while it is so far up (0: it stands on the chest, 1: it hangs) and so far before the wall
        public static double[] Picspot(Plan p, Picwall at, double up)
        {
            double k = up * up * (3 - 2 * up), y = PICFOOT + at.High + (at.Y - PICFOOT - at.High) * k, off = at.Off + .0006 + .012 * (1 - k) + .030 * Math.Sin(Math.PI * k); return new[] { (at.Side == 0 ? 1 : -1) * (p.A - off), y, at.S };
        }
    }

    // ---- at home
    public sealed partial class HouseLife
    {
        public const string GAZES = "picture"; const double WAITS = 2.0, LIFTS = 1.9, STANDS = 26;
        public Rooms.Picwall Art { get; private set; } public double ArtUp { get; private set; } = 1; public bool ArtNew { get; private set; }      // ArtUp: 0 on the chest .. 1 on its nail; ArtNew: it was brought just now
        public double ArtT { get; private set; } = 99; double artWaits; Spot artAt; readonly List<Spot> artBeside = new List<Spot>();
        // how far it swings on its nail, in radians
        public double ArtSways => !ArtNew && ArtT > 9 ? 0 : ArtUp < 1 ? .11 * ArtUp * ArtUp * Math.Cos((1 - ArtUp) * 7) : .11 * Math.Exp(-.85 * ArtT) * Math.Cos(4.6 * ArtT);
        // there is a picture of the player's in this room; fresh: it comes now
        public void Admire(bool fresh)
        {
            if (Art == null)
            {
                Art = Rooms.Picplace(P); if (Art == null) return; int s = Art.Side == 0 ? 1 : -1; double u = s * (P.A - .190); artAt = new Spot { Place = GAZES, Does = "любуется вашей картиной", U = u, W = Art.S, FromU = u, FromW = Aisle, Rot = s * Math.PI / 2, Stance = Figure.Stance.Stand, Hands = Figure.Hands.Down, Child = true, Beat = 6 }; Spots.Add(artAt);
            }
            if (!fresh || ArtNew) return; ArtNew = true; ArtUp = 0; ArtT = 0; artWaits = 0; artAt.Hands = Figure.Hands.Up; artAt.Does = "вешает вашу картину"; foreach (int e in new[] { -1, 1 }) { int s = Art.Side == 0 ? 1 : -1; double w = Math.Min(P.B - .055, Art.S + e * .135), u = s * (P.A - .225); var by = new Spot { Place = GAZES, Does = "смотрит на вашу картину", U = u, W = w, FromU = u, FromW = Aisle, Rot = s * (Math.PI / 2 + e * .32), Stance = Figure.Stance.Stand, Hands = Figure.Hands.Down, Child = true, Beat = 9 }; artBeside.Add(by); Spots.Add(by); }
            foreach (var o in List) if (o.At != null && o.At.Place != GAZES && !o.At.Sleeps) o.Stays = Math.Min(o.Stays, .2);
        }
        // the places before it, as long as it is new: the nail is for one who is grown up
        List<Spot> Gazers(One o, List<Spot> free) { if (!ArtNew) return null; if (!o.Child && free.Contains(artAt)) return new List<Spot> { artAt }; var at = free.FindAll(s => artBeside.Contains(s)); return at.Count > 0 ? at : null; }
        bool Gazing(One o) => ArtNew && o.At != null && (o.At == artAt || artBeside.Contains(o.At));
        void Picturing(double dt)
        {
            if (Art == null) return; if (!ArtNew) { ArtT += dt; return; } if (ArtUp < 1)
            {
                artWaits += dt; if (ArtUp > 0 || artWaits > 9 || artWaits > WAITS && List.Exists(o => o.At == artAt && o.Settled)) ArtUp = Math.Min(1, ArtUp + dt / LIFTS); if (ArtUp < 1) return; ArtT = 0; artAt.Hands = Figure.Hands.Down; artAt.Does = "любуется вашей картиной"; return;
            }
            ArtT += dt; if (ArtT < STANDS) return; ArtNew = false; foreach (var by in artBeside) { Spots.Remove(by); foreach (var o in List) if (o.At == by) o.Stays = 0; } artBeside.Clear();
        }
    }

    public static partial class Herds
    {
        static readonly double[][] AGWOODS = { C2x(.420, .205, .060), C2x(.800, .720, .560), C2x(.150, .062, .024) };
        static double[] C2x(double r, double g, double b) => new[] { r, g, b };
        // the frame with its white edge, seen from the front: to the right, up, into the room; its middle at 0, its back on the wall. wood as in Core/Artware: oak, pale, dark
        public static void Artframe(Sculpt m, int wood, double half, double high)
        {
            var c = AGWOODS[wood % AGWOODS.Length]; var gold = C(.810, .530, .130); const double RIM = .0056, DEEP1 = .0062;
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * (half - RIM), 0, DEEP1), C(RIM, high, DEEP1), Lit(c, s < 0 ? 1.0 : .90), 1284 + s, 2, .2); Beam(m, C(0, s * (high - RIM), DEEP1), C(half - RIM * 1.9, RIM, DEEP1), Lit(c, s > 0 ? 1.12 : .82), 1287 + s, 2, .2); Beam(m, C(s * (half - RIM * 2.25), 0, .0044), C(.0011, high - RIM * 2, .0044), gold, 1290 + s, 1, .1); Beam(m, C(0, s * (high - RIM * 2.25), .0044), C(half - RIM * 2, .0011, .0044), gold, 1293 + s, 1, .1); }
            double x = half - RIM * 1.9, y = high - RIM * 1.9; int f = m.Count; foreach (var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) m.Corner(C(a * x, b * y, .0040), C(0, 0, 1), C(.86, .83, .75)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); f = m.Count; foreach (var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) m.Corner(C(a * x, b * y, .0012), C(0, 0, -1), Lit(c, .5)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
            // the cord and the nail it hangs on
            var nail = C(0, high + .0200, .0062); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * half * .42, high - .0020, .0050), nail }, new[] { .0011, .0011 }, C(.56, .42, .24), t => 1, 5); Orb(m, nail, .0036, .0036, .0036, t => gold, 9, 6);
        }
        static void AgOak(Sculpt m) => Artframe(m, 0, .122, .1049); static void AgPale(Sculpt m) => Artframe(m, 1, .108, .0925); static void AgDark(Sculpt m) => Artframe(m, 2, .083, .0719);
    }
}
