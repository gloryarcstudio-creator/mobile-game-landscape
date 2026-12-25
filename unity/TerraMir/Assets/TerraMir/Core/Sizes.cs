// Step U848: how many pixels one point of the interface takes. The whole interface is drawn in points: a line of text is 15 of them, a button 40.
using System;

namespace TerraMir.Core
{
    public static class Sizes
    {
        public const double TEXT = 15, LEGIBLE = 2.05;            // the usual letters in points; the least they should measure on the screen, in millimetres

        // w, h: the part of the screen that can be used, in pixels
        public static float Unit(float w, float h, bool large) => large ? Math.Max(.65f, Math.Min(3.4f, Math.Min(w / 900, h / 460))) : Math.Max(.65f, Math.Min(2.4f, Math.Min(w / 960, h / 540)));

        // whether the letters are too small in the hand; dpi: pixels in an inch, 0 when the device does not say
        public static bool Small(float unit, float dpi) => dpi >= 200 && TEXT * unit * 25.4 / dpi < LEGIBLE;
    }
}
