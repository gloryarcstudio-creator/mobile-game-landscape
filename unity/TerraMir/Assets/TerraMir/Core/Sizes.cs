// Step U848: how many pixels one point of the interface takes. The whole interface is drawn in points: a line of text is 15 of them, a button 40.
using System;

namespace TerraMir.Core
{
    public static class Sizes
    {
        public const double TEXT = 15, LEGIBLE = 2.05;            // the usual letters in points; the least they should measure on the screen, in millimetres

        // w, h: the part of the screen that can be used, in pixels
        public static float Unit(float w, float h, bool large) => large ? Math.Max(.65f, Math.Min(3.4f, Math.Min(w / 900, h / 460))) : Math.Max(.65f, Math.Min(2.4f, Math.Min(w / 960, h / 540)));

        // Step U971: where a sheet that is so high begins between the upper and the lower edge, all in pixels. On a tablet or an unfolded phone there is room below: a sheet that is lower than the screen stands a
        // little above its middle and not under the upper edge. steady: one whose height changes from tab to tab stays where the highest of them would be, or its tabs would run away from the finger
        public const float BELOW = 34, OVER = 30, ROOMY = 700, TYPING = 9999;      // points: what is left free, above and in all; how high a long list becomes at the most; steady of a sheet where one types: at the top, over the keyboard
        public static float SheetTop(float top, float bottom, float high, float u, float steady = 0) => top + OVER * u + Math.Max(0, bottom - top - BELOW * u - Math.Max(high, steady)) * .4f;

        // whether the letters are too small in the hand; dpi: pixels in an inch, 0 when the device does not say
        public static bool Small(float unit, float dpi) => dpi >= 200 && TEXT * unit * 25.4 / dpi < LEGIBLE;
    }
}
