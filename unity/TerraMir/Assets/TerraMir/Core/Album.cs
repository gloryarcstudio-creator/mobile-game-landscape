// Step U715: the album of the notebook: where the photograph of a sight is taken from and how wide. A thing that is near is photographed along the way the
// player sees it, but from a few steps, so that no tree stands between; what is seen from afar (the moon, a rainbow, the balloon) from the player's own place.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Album
    {
        public const double HUGE = 14;                 // what is larger than this is not one thing
        const double THING = 1.1, STEPS = 6;           // the size where it is not known (a resident, a child); how far the camera stands, and more for a large thing

        const double LEAST = .75;                      // a butterfly
        const double PERSON = 1.9;                     // a resident at work is in the picture whole, whatever the thing in their hands

        // X, Y, Z: the camera's place; wide: so much of the land is in the picture; angle: the field of view, degrees; far: how far the picture reaches; close: it was taken from close by (Close)
        public struct Pose { public double X, Y, Z, Wide, Angle, Far; public bool Near; }

        // Step U1173: a photograph as somebody would take it who stands beside the thing, and not a cutting from the map, where everybody was seen from above and often from behind: before the face of who has one
        // and a little higher than they are, from where the camera of a walk finds room (Core/Stroll). The top of the picture stays under the horizon, for over the map there is no sky.
        public const double RISE = .42, DOWN = .30, SKY = .06, LARGEST = 4; const double DIVES = .75, DEEP = .5, PART = .6, REACH = 140, SMALL = .42;      // SMALL: a butterfly, from close by
        public static bool Near(string key, bool afar, double size) => !afar && size <= LARGEST && WideOf(key) == 0 && !Notebook.OfSky(key);

        // by: a camera of a walk that knows the land; yaw: where the player looks from, as Stroll.Yaw; x, y, z: the thing; turn: which way it faces, NaN: not known; floor: the ground under it; feet: of the resident
        // who is busy there, NaN: none. False: there is no room, it is taken as the player sees it
        public static bool Close(Stroll by, double yaw, double x, double y, double z, double size, double turn, double floor, double feet, out Pose p)
        {
            bool people = !double.IsNaN(feet); var it = new Company(); double s = size > 0 ? size : THING, wide = Math.Max(people ? PERSON : SMALL, s * 1.5 + (people ? .45 : .20)), far; p = default;
            it.Set(x, y, z, s, floor, turn, 0, 0); double from = it.From(yaw), rot = double.IsNaN(turn) ? Stroll.Wrap(yaw + Math.PI) : turn;
            if (people) { far = Math.Max(Stroll.DIST, wide * 1.4); by.Ahead = 0; by.Fit(Stroll.HEAD, far, RISE, DOWN); by.Begin(x, feet, z, rot, from); }
            else { far = Math.Max(it.Dist, wide * 1.4); by.Ahead = 0; by.Fit(0, far, it.Under ? DIVES : RISE, it.Under ? DEEP : DOWN); by.Begin(it.X, it.Y, it.Z, rot, from); }
            if (by.Dist < far * PART) return false; double[] eye = new double[3], at = new double[3]; by.Pose(eye, at); double d = Math.Sqrt((eye[0] - x) * (eye[0] - x) + (eye[1] - y) * (eye[1] - y) + (eye[2] - z) * (eye[2] - z));
            p.X = eye[0]; p.Y = eye[1]; p.Z = eye[2]; p.Wide = wide; p.Near = true; p.Far = REACH; double down = Math.Asin(Math.Min(1, Math.Max(0, eye[1] - y) / d)); p.Angle = Math.Min(60, Math.Min(Degrees(wide, d), Math.Max(12, 2 * (down - SKY) * 180 / Math.PI)));
            return true;
        }

        // step U1212: somebody's likeness: from the waist up, from a little to the side of where they look; feet: the ground they stand on, high: how tall they are. Of several places the one from which they are really
        // seen: a camera of a walk does not mind the haystack that a child plays at, for its way begins in it, so one looks back from there
        static readonly double[] SIDES = { .38, -.38, .85, -.85, 1.35, -1.35 };
        public static bool Likeness(Stroll by, double x, double feet, double z, double high, double turn, out Pose p)
        {
            const double UP = .66, OFF = 2.6, FROM = .30, FACE = .25; double y = feet + high * UP, far = high * OFF, wide = high * 1.36, best = -1; double[] eye = new double[3], at = new double[3]; p = default;
            for (int k = 0; k < SIDES.Length && best < .95; k++)
            {
                by.Ahead = 0; by.Fit(high * UP, far, FROM, FROM - .06); by.Begin(x, feet, z, turn, turn + SIDES[k]); if (by.Dist < far * PART) continue; by.Pose(eye, at); double ux = x - eye[0], uy = y - eye[1], uz = z - eye[2], d = Math.Sqrt(ux * ux + uy * uy + uz * uz), way = d - high * .3; if (-(ux * Math.Sin(turn) + uz * Math.Cos(turn)) < FACE * TerraMath.JsHypot(ux, uz)) continue;      // the camera has gone round behind them
                double seen = Math.Min(1, by.Open(eye[0], eye[1], eye[2], ux / d, uy / d, uz / d, way) / way) - .02 * k; if (seen <= best) continue;
                best = seen; double down = Math.Asin(Math.Min(1, Math.Max(0, -uy) / d)); p.X = eye[0]; p.Y = eye[1]; p.Z = eye[2]; p.Wide = wide; p.Near = true; p.Far = REACH; p.Angle = Math.Min(Degrees(wide, d), Math.Max(14, 2 * (down - SKY) * 180 / Math.PI));
            }
            return best >= 0;
        }

        public static Pose Of(double camX, double camY, double camZ, double x, double y, double z, double size, bool afar, bool people, double wide = 0)
        {
            double dx = camX - x, dy = camY - y, dz = camZ - z, d = Math.Max(1e-3, Math.Sqrt(dx * dx + dy * dy + dz * dz)), s = size > 0 ? size : THING; var p = new Pose();
            if (afar)
            {
                p.X = camX; p.Y = camY; p.Z = camZ; p.Wide = Math.Max(11, s * 1.7); p.Angle = Math.Min(46, Math.Max(15, Degrees(p.Wide, d))); p.Far = 300;
                return p;
            }
            double at = Math.Min(d, wide > 0 ? wide * 1.6 : STEPS + s); p.X = x + dx / d * at; p.Y = y + dy / d * at; p.Z = z + dz / d * at;
            p.Wide = wide > 0 ? wide : Math.Min(11, Math.Max(people ? PERSON : LEAST, s * 1.5 + .45)); p.Angle = Math.Min(60, Degrees(p.Wide, at)); p.Far = at + 45;
            return p;
        }

        // what is larger than the mesh it is known by: the waterspout with its cloud, the bear's rapids, the brooks
        static readonly Dictionary<string, double> WIDE = new Dictionary<string, double> { ["vsm282"] = 9, ["rainbarrel"] = 1.9, ["windmill"] = 5, ["waterwheel"] = 3, ["inn"] = 4, ["stable"] = 3.5, ["mist"] = 6, ["brk353"] = 7, ["rdn357"] = 3, ["brf368"] = 3, ["glowsea236"] = 8, ["dew232"] = 2.5 };
        public static int Wides => WIDE.Count;
        public static double WideOf(string key) => WIDE.TryGetValue(key, out double w) ? w : 0;

        static double Degrees(double wide, double at) => 2 * Math.Atan2(wide / 2, at) * 180 / Math.PI;
    }
}
