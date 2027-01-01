// Step U1261: what stands on the deck of a ship that was built on the slip (Core/Shipware): mast, yard and ropes, the sail in two colours, the pennant, those who sail it, the lantern. Drawn for the ship that leaves the slip
// (Core/Shipwrights) and for one that comes back (Core/Homecoming), in the hull's own coordinates.
using System;

namespace TerraMir.Core
{
    public sealed class Shiprig
    {
        readonly ResidentScene.Part mast, ropes, sail, stripes, pennant, man, mate, lamp, flame; static double SStep(double a, double b, double v) => Evening.Sstep(a, b, v);
        internal Shiprig(ResidentScene s)
        {
            mast = s.Extra("own_sy_mast", true); ropes = s.Extra("own_sy_ropes", false); sail = s.Extra("own_sy_sail", true, true); stripes = s.Extra("own_sy_stripes", true, true); pennant = s.Extra("own_sy_pennant", true, true); man = s.Extra("own_ferry_man", true); mate = s.Extra("own_sy_mate", true); lamp = s.Extra("own_stl_lamp", true); flame = s.Extra("rs_wm_core", false, false, 0xffd27a);
        }

        // those who sail it: one at the tiller, one on the hatch; up under 1: they come up from below
        internal void Crew(double[] hull, double up) { double e = SStep(0, 1, up); if (e <= 0) return; man.Put(hull, M4.T(.105, Skiffs.Deckat(.1) + .045 - .36 * (1 - e), .090), M4.S(.95, .95, .95)); mate.Put(hull, M4.T(0, Skiffs.Deckat(.56) + .047 - .40 * (1 - e), Skiffs.Along(.56) + .07), M4.RY(.35), M4.S(1.2, 1.2, 1.2), M4.T(-.105, 0, -.408)); }

        // the lantern stands on the deck before the sail; in the evening it lights the sail, those on board and the water beside it (lights: no other lantern has this light just now)
        internal void Lantern(double[] hull, double eve, bool lights, ResidentScene.Light glow, ResidentScene.Light pool, double water)
        {
            const double S = 1.45; double e = SStep(.30, .55, eve), z = Skiffs.Along(.63), y = Skiffs.Deckat(.63); lamp.Put(hull, M4.T(.17, y + .089 * S, z), M4.S(S, S, S)); if (e <= 0) return; flame.Put(hull, M4.T(.17, y + .089 * S, z), M4.S(S, S, S)); if (!lights) return;
            double X(double a, double b, double c, int k) => hull[k] * a + hull[4 + k] * b + hull[8 + k] * c + hull[12 + k]; glow.On = true; glow.Walks = true; glow.Far = 3.2; glow.X = X(.17, y + .16, z + .06, 0); glow.Y = X(.17, y + .16, z + .06, 1); glow.Z = X(.17, y + .16, z + .06, 2); glow.Power = 1.5 * e;
            pool.On = true; pool.X = X(.30, 0, z, 0); pool.Y = water + .012; pool.Z = X(.30, 0, z, 2); pool.Ry = Math.Atan2(hull[8], hull[10]); pool.Wide = 1.1; pool.Long = 1.7; pool.Alpha = .30 * e;
        }

        // raised: how far the mast stands, 0..1; spread: how far the sail has come down from its yard; t: a clock for what the wind moves, still: it moves nothing
        internal void Draw(double[] hull, Shipbook ship, double raised, double spread, double t, bool still)
        {
            if (raised <= 0) return; double z = Skiffs.Along(Skiffs.MASTAT), foot = Skiffs.Deckat(Skiffs.MASTAT), up = SStep(.06, .80, raised), a = -1.50 * (1 - up), size = SStep(0, .10, raised); mast.Put(hull, M4.T(0, foot, z), M4.RX(a), M4.S(size, size, size), M4.T(0, -foot, -z)); double k = SStep(.80, 1, raised); if (k > .02) ropes.Put(hull, M4.T(0, .70, 0), M4.S(1, k, 1), M4.T(0, -.70, 0));
            double w = raised < 1 ? 0 : .05 + .95 * SStep(.05, .75, spread), sway = still ? 0 : .03 * Math.Sin(t * 1.7); if (w > 0) { var c = Evening.Lin(0xf7efdc); sail.In(c).Put(hull, M4.T(0, Skiffs.YARDAT, z + .036), M4.S(1, w, Math.Max(.1, (w + sway) * w))); stripes.In(ship.Paint(Skiffs.STRAKES - 1)).Put(hull, M4.T(0, Skiffs.YARDAT, z + .036), M4.S(1, w, Math.Max(.1, (w + sway) * w))); }
            if (k > .5) pennant.In(ship.Paint(Skiffs.STRAKES - 2)).Put(hull, M4.T(0, Skiffs.MASTTOP - .050, z), M4.RY(-1.05 + (still ? 0 : .16 * Math.Sin(t * 2.3))));
        }
    }
}
