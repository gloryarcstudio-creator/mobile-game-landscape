using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // Step U875: a walk through the valley beside a resident. The camera goes low behind them, turns after them unhurriedly, comes round to their face when they stop, stays out of houses, crowns and
    // slopes, and the finger looks round. In the world's coordinates as drawn, y up; the camera stands at the head of the one it goes with + Dist · (sin Yaw · cos Pitch, sin Pitch, cos Yaw · cos Pitch).
    public sealed class Stroll
    {
        public const double HEAD = .40, OVER = .38, DIST = 3.3, NEAREST = 1.5, FARTHEST = 7, PITCH = .20, LOWEST = .04, HIGHEST = 1.25, ROOM = .22;
        const double FREE = 4, STANDS = 2.5, EACH = .2, FASTEST = .8, LEASH = 1.1, GRASS = .2; public const double WAIST = .14; public const double ASIDE = .75;            // so long after the finger it does not turn by itself; after so long at one place it comes round, so far from the face; how often it looks for a better place
        static readonly double[] SIDE = { 0, .3, -.3, .6, -.6, .95, -.95, 1.35, -1.35, 1.8, -1.8, 2.4, -2.4 }, UP = { 0, -.13, .12, .26, .45, .7, 1.05 };
        public double X, Y, Z, Yaw, Pitch, Dist;                     // where the head is taken to be, how the camera stands now
        double wantPitch = PITCH, wantDist = DIST, hand, px, pz, stood, next, goalYaw, goalPitch, aim, turns, lifts, head = HEAD, waist = WAIST, leash = LEASH, nearest = NEAREST, farthest = FARTHEST, quick = 7, low = .7; bool begun;
        // step U1093: beside somebody quick, on a bicycle or on a horse, the camera keeps up more closely, or it looks at the road behind them. FLEET: nobody is quicker, that was a leap to another place
        const double KEEPS = 6, FLEET = 12; double fleet, wasX, wasZ;
        public double Ahead = 1; double ahead = 1;                    // step U923: how much more than the companion is to be seen before them, 0 to 1: one that flies is looked at itself, or it is low in the picture under a great sky
        public bool Bower;                                           // step U1014: it sits in a tree, whose leaves before it are sifted out (Shaders/Beside): they hide nothing
        public double Lowest = LOWEST;                               // the lowest the camera may go; below 0 it looks up at a bird (Core/Company)
        // how far the camera may go from a point in a direction (a unit vector), at most so far
        public Func<double, double, double, double, double, double, double, double> Open = (x, y, z, ux, uy, uz, far) => far;

        // step U894: how much the others who stand about hide of a place (the last three) from an eye (the first three), 0 to 1 (Core/Bystanders.Hide)
        public Func<double, double, double, double, double, double, double> Hidden = (ex, ey, ez, x, y, z) => 0;

        // step U1097: the ground at a place, NaN where it is not known. The camera follows softly, so that at a ledge it went through the ground for a while: the land had a hole there and what lies under it was seen.
        // Now it is lifted over the edge of a ledge, and before a wall that is higher than LIP it comes nearer at once; but what it has under it already is no wall, when they go down from there it stays above.
        // LENS: how far before the eye the picture begins; CONE: how steeply it rises towards an edge; under: the ground right under the eye in the last frame
        public Func<double, double, double> Ground; const double LENS = .27, LIP = .6, CONE = 2.2, SINKS = 3; static readonly double[] RINGS = { 0, .14, .27, .42, .60 }; double under = double.NegativeInfinity, snug = 1; public double Lift { get; private set; }

        // how much higher the eye has to be at that distance; wall: more than a ledge stands in the lens
        double Need(double dist, out bool wall, out double top)
        {
            double c = Math.Cos(Pitch), ex = X + dist * c * Math.Sin(Yaw), ey = Y + dist * Math.Sin(Pitch), ez = Z + dist * c * Math.Cos(Yaw), fx = -Math.Sin(Yaw), fz = -Math.Cos(Yaw), high = Math.Max(0, dist * Math.Sin(Pitch) + Lift), clear = .14 * snug + .20 * snug * high / Math.Sqrt(high * high + dist * dist * c * c), most = 0; wall = false; top = double.NegativeInfinity;
            foreach (double r in RINGS) for (int k = 0; k < (r == 0 ? 1 : 10); k++)
                {
                    double w = Math.PI * k / 5, a = r * snug * Math.Cos(w), b = r * snug * Math.Sin(w), g = Ground(ex + fx * a + fz * b, ez + fz * a - fx * b); if (double.IsNaN(g)) continue;      // what lies behind the eye is not in the picture so soon
                    double need = g + clear - ey, off = Math.Max(0, Math.Sqrt((a < 0 ? 4 * a * a : a * a) + b * b) - LENS * snug); if (need > LIP && g > under + .10) { wall |= off <= 0; continue; } if (r == 0) top = g; most = Math.Max(most, need - off * CONE);
                }
            return most;
        }
        void Over(double dt)
        {
            double need = Need(Dist, out bool wall, out double top);
            if (wall)
            {
                double free = low * .6, shut = Dist; for (double d = Dist - .1; d > free; d -= .1) { Need(d, out bool there, out _); if (!there) { free = d; break; } shut = d; }
                for (int k = 0; k < 5; k++) { double d = (free + shut) / 2; Need(d, out bool there, out _); if (there) shut = d; else free = d; } Dist = free; need = Need(Dist, out _, out top);
            }
            under = top; Lift = Math.Max(need, Lift * Math.Exp(-SINKS * dt)); if (Lift < 1e-4) Lift = 0;
        }

        // step U877: with whom: the height of the head over the feet, from how far and how high; quick: how closely the camera keeps up. Without anything: a resident
        public void Fit(double head = HEAD, double dist = DIST, double pitch = PITCH, double lowest = LOWEST, double quick = 7)
        {
            this.head = head; wantDist = dist; wantPitch = Math.Max(lowest, pitch); Lowest = lowest; this.quick = quick; waist = Math.Min(WAIST, head > 0 ? head * .35 : dist * .04); leash = Math.Min(LEASH, dist / 3); nearest = Math.Min(NEAREST, dist * .5); farthest = Math.Max(FARTHEST, dist * 1.3); low = Math.Min(.7, dist * .4); snug = Math.Max(.4, Math.Min(1, dist / 1.25)); next = 0;
        }

        // step U1178: it has turned out larger or smaller than it was taken for: as much farther or nearer, and what the player has turned stays
        public void Resize(double was, double dist)
        {
            wantDist *= dist / was; waist = Math.Min(WAIST, dist * .04); leash = Math.Min(LEASH, dist / 3); nearest = Math.Min(NEAREST, dist * .5); farthest = Math.Max(FARTHEST, dist * 1.3); low = Math.Min(.7, dist * .4); snug = Math.Max(.4, Math.Min(1, dist / 1.25)); next = 0;
        }

        // feet at x, y, z; rot: which way they face; from: on which side the camera begins, where it is not behind them
        public void Begin(double x, double y, double z, double rot, double from = double.NaN)
        {
            X = x; Y = y + head; Z = z; wasX = x; wasZ = z; fleet = 0; Leash(x, z, rot, from); hand = stood = turns = lifts = 0; begun = true; ahead = Ahead; Yaw = aim = goalYaw = Wrap(double.IsNaN(from) ? rot + Math.PI : from); goalPitch = Pitch = wantPitch; Look(Yaw, true); Yaw = goalYaw; Pitch = goalPitch; Dist = Math.Max(low, Math.Min(wantDist, Way(Yaw, Pitch))); Lift = 0; under = double.NegativeInfinity; if (Ground != null) Over(0);
        }
        // someone else: the camera goes over to them
        public void Over(double x, double z, double rot, double from = double.NaN) { wasX = x; wasZ = z; fleet = 0; Leash(x, z, rot, from); aim = Wrap(double.IsNaN(from) ? rot + Math.PI : from); hand = stood = next = 0; }
        // step U1014: beside one that stands (the camera is before its face) the leash is slack: it was taut, and the first breath the animal took led the camera round behind it
        void Leash(double x, double z, double rot, double from) { double k = double.IsNaN(from) || Math.Abs(Wrap(from - rot - Math.PI)) < .1 ? leash : 0; px = x - Math.Sin(rot) * k; pz = z - Math.Cos(rot) * k; }

        public void Turn(double yaw, double pitch) { Yaw = aim = goalYaw = Held(Wrap(Yaw + yaw)); wantPitch = Math.Max(Lowest, Math.Min(Highest, wantPitch + pitch)); hand = FREE; }
        public void Zoom(double k) { wantDist = Math.Max(nearest, Math.Min(farthest, wantDist * k)); next = 0; }

        public double Front, Swing;       // step U1195: the camera stays so far to both sides of this direction (Company.Swing), and lower than STEEPEST; 0: it may go all round
        const double STEEPEST = .80; double Highest => Swing > 0 ? STEEPEST : HIGHEST; double Held(double yaw) => Swing > 0 ? Wrap(Front + Math.Max(-Swing, Math.Min(Swing, Wrap(yaw - Front)))) : yaw;
        public double Aside = ASIDE;      // step U1190: how far beside the face of one who stands (Company.Aside)
        public void Update(double dt, double x, double y, double z, double rot)
        {
            if (!begun || dt <= 0) return; if (dt > 1e-4) { double pace = Math.Sqrt((x - wasX) * (x - wasX) + (z - wasZ) * (z - wasZ)) / dt; if (pace < FLEET) fleet += (pace - fleet) * (1 - Math.Exp(-5 * dt)); } wasX = x; wasZ = z; double k = 1 - Math.Exp(-Math.Max(quick, KEEPS * fleet) * dt); if (wantPitch < Lowest) wantPitch = Lowest; ahead += (Ahead - ahead) * (1 - Math.Exp(-1.6 * dt)); X += (x - X) * k; Y += (y + head - Y) * k * (.7 + .3 * Math.Min(1, fleet / 3)); Z += (z - Z) * k;
            if (Bower) { px = x; pz = z; } double lx = px - x, lz = pz - z, l = Math.Sqrt(lx * lx + lz * lz); bool goes = l > leash + 1e-6, stops = stood <= STANDS; if (goes) { px = x + lx / l * leash; pz = z + lz / l * leash; }      // as on a leash: steps to and fro at one place turn nothing
            stood = goes ? 0 : stood + dt; if (hand > 0) hand -= dt;
            if (hand <= 0) { if (goes) aim = Math.Atan2(lx, lz); else if (stops && stood > STANDS) { double face = Wrap(rot + Aside), other = Wrap(rot - Aside); if (Math.Abs(Wrap(other - Yaw)) < Math.Abs(Wrap(face - Yaw))) face = other; aim = Round(face) ? face : Yaw; } if (Swing > 0) aim = Held(aim); }
            if ((next -= dt) <= 0) { next = EACH; Look(hand > 0 ? Yaw : aim, hand <= 0); goalPitch = Rise(Yaw); }
            double soft = 1 - Math.Exp(-5 * dt), most = Dist < 1.3 ? FASTEST * 1.6 : FASTEST; turns += ((hand > 0 ? 0 : Math.Max(-most, Math.Min(most, 1.2 * Wrap(goalYaw - Yaw)))) - turns) * (hand > 0 ? 1 : soft); Yaw = Wrap(Yaw + turns * dt);      // it starts and stops softly
            if (hand > 0) { lifts = 0; Pitch += (goalPitch - Pitch) * (1 - Math.Exp(-9 * dt)); } else { lifts += (Math.Max(-FASTEST, Math.Min(FASTEST, 1.6 * (goalPitch - Pitch))) - lifts) * (1 - Math.Exp(-6.4 * dt)); Pitch += lifts * dt; }
            double to = Math.Max(low, Math.Min(wantDist, Way(Yaw, Pitch))); Dist += (to - Dist) * (1 - Math.Exp((to < Dist ? -6 : -1.6) * dt)); if (Ground != null) Over(dt);
        }

        // whether it can go round to there without coming close
        bool Round(double yaw) { double off = Wrap(yaw - Yaw); for (int k = 1; k <= 4; k++) if (Cost(Yaw + off * k / 4, wantPitch) > .9 && Cost(Yaw + off * k / 4, wantPitch + .26) > .9) return false; return true; }

        double Way(double yaw, double pitch) { double c = Math.Cos(pitch), far = wantDist + ROOM, ux = Math.Sin(yaw) * c, uz = Math.Cos(yaw) * c, all = Open(X, Y, Z, ux, Math.Sin(pitch), uz, far) - ROOM; for (double d = all; d >= CLOSE; d -= .12) if (!Barred(X + ux * d, Y + Math.Sin(pitch) * d, Z + uz * d, ux, uz)) return d; return all; }
        // step U1091: whether a post stands right before the lens there (Core/ViewLine): the camera comes nearer until it is behind it, but not nearer than CLOSE
        public Func<double, double, double, double, double, bool> Barred = (x, y, z, ux, uz) => false; const double CLOSE = 1.1;

        // the lowest height with room enough where the camera is just now, also while it goes round
        double Rise(double yaw)
        {
            double least = 1e9, best = wantPitch; foreach (double up in UP) { double p = wantPitch + up; if (up != 0 && (p > Highest || p < Lowest)) continue; double cost = High(up) - (Math.Abs(p - goalPitch) < .07 ? .15 : 0); if (cost > least) continue; cost += Cost(yaw, p); if (cost < least) cost += Veiled(yaw, p); if (cost < least) { least = cost; best = p; } }
            return best;
        }
        // step U974: from high above neither the way ahead is seen nor the sky, only roofs: that is worth more trouble than to look over a hedge
        // step U1017: a tree's trunk or a table on the way round was still enough for it: the camera goes a little nearer to them instead
        const double STEEP = .45, LOFTY = 4; static double High(double up) => 1.4 * Math.Abs(up) + LOFTY * Math.Max(0, up - STEEP);
        double Cost(double yaw, double pitch) { double miss = Math.Max(0, wantDist - Way(yaw, pitch)) / wantDist; return (Down ? 6 : 2) * miss + (miss > .6 ? 1 : 0); }

        // more than the head should be seen, not only over a ridge or a flower bed; and the eye itself is not among the grass
        double Veiled(double yaw, double pitch)
        {
            double c = Math.Cos(pitch), d = Math.Max(low, Math.Min(wantDist, Way(yaw, pitch))), ex = d * c * Math.Sin(yaw), ey = d * Math.Sin(pitch), ez = d * c * Math.Cos(yaw), up = ey + waist, l = Math.Sqrt(ex * ex + up * up + ez * ez), far = Math.Max(.1, l - ROOM);
            // an animal may lie close behind a stone, or inside what is taken for its bounds: the eye should have as little of that before it as can be
            double hid = 0; if (head <= 0 && !Bower) { double dist = Math.Sqrt(ex * ex + ey * ey + ez * ez); hid = Math.Max(0, Math.Min(1.2, dist - Open(X + ex, Y + ey, Z + ez, -ex / dist, -ey / dist, -ez / dist, dist) - .15)); }
            return 1.6 * hid + (Down ? 1.2 * (1 - Below(X + ex, Y + ey, Z + ez) / OVERLAND) : 0) + (Open(X, Y - waist, Z, ex / l, up / l, ez / l, far) < far - .15 ? .8 : 0) + (Open(X + ex, Y + ey, Z + ez, 0, -1, 0, GRASS) < GRASS ? .25 : 0) + .6 * Hidden(X + ex, Y + ey, Z + ez, X, Y - waist, Z) + Shut(X + ex, Y + ey, Z + ez, -ex, -ez, head > 0 ? BESIDE : Math.Min(BESIDE, d * .6));
        }

        // step U909: what stands close before the lens at one side of the picture, a roof, a tent or a crown, is as much in the way as what stands behind the camera: four looks from the eye to the left and the right
        // step U923: beside an animal too, as far as the way to it is long: a wall or the blade of the sawmill filled half the picture of a grasshopper
        const double SHUT = 1.4, BESIDE = 1.3; static readonly double[] LOOKS = { .34, -.34, .66, -.66 };
        double Shut(double x, double y, double z, double fx, double fz, double beside)
        {
            double l = Math.Sqrt(fx * fx + fz * fz), sum = 0; if (l < 1e-6) return 0; fx /= l; fz /= l;
            double steep = Down ? .5 : 0, cp = Math.Cos(steep), sp = Math.Sin(steep); foreach (double a in LOOKS) { double s = Math.Sin(a), c = Math.Cos(a); sum += 1 - Open(x, y, z, (fx * c + fz * s) * cp, -sp, (fz * c - fx * s) * cp, beside) / beside; }
            return SHUT * sum / LOOKS.Length;
        }

        // where to go: as near to the wanted side and as low as there is room for; where it stands already is a little better than anywhere else, so that it does not waver
        const double OVERLAND = .9;      // step U1191: from a ledge close above its grass a quarter of the picture was that ledge
        double Below(double x, double y, double z) { double low = Math.Max(0, Open(x, y, z, 0, -1, 0, OVERLAND)); for (int k = 0; k < 4; k++) low = Math.Min(low, Math.Max(0, Open(x + (k < 2 ? (2 * k - 1) * .45 : 0), y, z + (k > 1 ? (2 * k - 5) * .45 : 0), 0, -1, 0, OVERLAND))); return low; }
        public bool Down;      // step U1187: it looks down into a room without its roof: what stands before the lens is looked for that way
        void Look(double yaw, bool around)
        {
            double least = 1e9, wasYaw = goalYaw; yaw = Held(yaw);
            for (int q = 0; q < (around ? SIDE.Length : 1); q++) for (int h = 0; h < UP.Length; h++)
            {
                double a = Wrap(yaw + SIDE[q]), p = wantPitch + UP[h], cost = .5 * Math.Abs(SIDE[q]) + High(UP[h]); if (h > 0 && (p > Highest || p < Lowest) || cost > least || Swing > 0 && Math.Abs(Wrap(a - Front)) > Swing + 1e-6) continue;
                cost += Cost(a, p) - (Math.Abs(Wrap(a - wasYaw)) < .16 ? .3 : 0); if (cost < least) cost += Veiled(a, p);
                if (cost < least) { least = cost; goalYaw = a; goalPitch = p; }
            }
        }

        // step U1017: who of the residents is nearest to a place, no farther than so far; one who is on the way somewhere counts as so much nearer. Not those who swim or lie in a hammock
        public static Folk.Person Near(IEnumerable<Folk.Person> people, double x, double z, double way, double far = 1e9, Folk.Person but = null)
        {
            Folk.Person best = null; double least = 1e9; foreach (var f in people) { if (f == but || f.Swim || f.Ham) continue; double off = TerraMath.JsHypot(f.X - x, f.Z - z); if (off > far) continue; if (OnTheWay(f)) off -= way; if (off < least) { least = off; best = f; } }
            return best;
        }
        public static bool OnTheWay(Folk.Person f) => f.State == "walk" && f.Path != null && f.Path.Count - f.Pi > 3;

        // where the eye is and what it looks at: a little over the head, so that the way ahead is seen and not only a back; from high up at the head itself
        public void Pose(double[] eye, double[] at)
        {
            double c = Math.Cos(Pitch); eye[0] = X + Dist * c * Math.Sin(Yaw); eye[1] = Y + Dist * Math.Sin(Pitch) + Lift; eye[2] = Z + Dist * c * Math.Cos(Yaw);
            at[0] = X; at[1] = Y + ahead * OVER * Math.Max(0, 1 - Pitch / .9) * Math.Min(1, Dist / DIST); at[2] = Z;
        }
        public static double Wrap(double a) { while (a > Math.PI) a -= 2 * Math.PI; while (a < -Math.PI) a += 2 * Math.PI; return a; }
    }
}
