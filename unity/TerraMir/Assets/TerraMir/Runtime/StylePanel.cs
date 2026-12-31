// Step U1222 (Core/Homestyle): «Убранство» in a house one looks into: the colours of its walls, boards and curtains, a pattern, the chairs and the runner. Each touch changes the room at once; it is saved with the settlement.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool styleOpen, styleNew; float styleLift; Building styleOf; int[][] styleRows; int patternSize; Core.Rooms.Plan stylePlan; static readonly System.Random styleLuck = new System.Random();
        void ShutStyle() { styleOpen = false; styleOf = null; stylePlan = null; if (styleNew) { styleNew = false; View.SaveNow(); } }
        // the room moves up in the picture to make room for the panel: so much lower the camera looks
        double Stylelift() { styleLift = Mathf.MoveTowards(styleLift, styleOpen ? 1 : orderOpen ? .45f : 0, Time.unscaledDeltaTime * 2.5f); return .17 * Mathf.SmoothStep(0, 1, styleLift); }
        // true: the picture is done for now, because a button changed what is shown
        bool StyleKeys(Building b, float u, float left, float most, float bottom, float right, float w, float s)
        {
            if (b != styleOf) { bool on = styleOpen; ShutStyle(); styleOf = b; var plan = b.T == "house" && sites.RoomOf(b) != null ? Core.Rooms.Furnished(sites.RoomOf(b), View.Sites, b) : null; stylePlan = Homestyle.Goes(plan) ? plan : null; styleOpen = on && stylePlan != null; styleRows = null; patternSize = 0; }
            if (stylePlan == null) return false; if (Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "brush", "Убранство", styleOpen)) { styleOpen = !styleOpen; if (!styleOpen && styleNew) { styleNew = false; View.SaveNow(); } return true; } if (!styleOpen) return false;
            JournalStyles(u); Aim(u); stylePlan.Taste = b.Taste; styleRows ??= new int[Homestyle.PARTS][]; int rows = 0; for (int k = 0; k < Homestyle.PARTS; k++) if (Homestyle.Has(stylePlan, (Homestyle.Part)k)) rows++;
            float pad = 9 * u, row = 38 * u, name = 76 * u, gap = 6 * u, small = 44 * u, all = most - left - s - 8 * u; bool twice = all > 610 * u; int per = twice ? (rows + 1) / 2 : rows; float side = small + gap, bw = Mathf.Min(all, (twice ? 700 : 390) * u), bh = 2 * pad + per * row, by = bottom - bh, column = (bw - 2 * pad - side) / (twice ? 2 : 1); var bar = new Rect(left, by, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); int taste = b.Taste, at = 0;
            for (int k = 0; k < Homestyle.PARTS; k++)
            {
                var part = (Homestyle.Part)k; if (!Homestyle.Has(stylePlan, part)) continue; float x = left + pad + 2 * u + at / per * column, y = by + pad + at % per * row, room = column - name - 8 * u; at++; GUI.Label(new Rect(x, y, name, row), Homestyle.Names(stylePlan)[k], aimName);
                if (part == Homestyle.Part.Pattern) { int n = Homestyle.PATTERNS.Length, now = Homestyle.Get(taste, part); float early = 34 * u, wide = (room + early + 8 * u - (n - 1) * 2 * u) / n; int size = btn.fontSize;
                    if (patternSize == 0) { patternSize = size; foreach (string word in Homestyle.Patterns(stylePlan)) { int was = Lettering.Fit(btnOn, word, wide, .7f); patternSize = Mathf.Min(patternSize, btnOn.fontSize); btnOn.fontSize = was; } }      // all four as small as the longest has to be
                    btn.fontSize = btnOn.fontSize = patternSize; for (int q = 0; q < n; q++) if (Button(new Rect(x + name - early + q * (wide + 2 * u), y + 3 * u, wide, row - 6 * u), Homestyle.Patterns(stylePlan)[q], q == now)) taste = Homestyle.With(taste, part, q); btn.fontSize = btnOn.fontSize = size; }
                else { styleRows[k] ??= Homestyle.Row(stylePlan, part); int hit = Swatches(new Rect(x + name, y, room, row), styleRows[k], Homestyle.Now(stylePlan, part), u); if (hit >= 0) { taste = Homestyle.With(taste, part, Homestyle.Pick(stylePlan, part, hit)); SoundView.Now?.Sounds.Tap(); } }
            }
            float bx = bar.xMax - pad - small, high = (bh - 2 * pad - gap) * .5f; high = Mathf.Min(high, 44 * u); if (Key(new Rect(bx, by + pad, small, high), "dice", "", tip: "Случайное убранство")) taste = Homestyle.Chance(stylePlan, styleLuck); if (Key(new Rect(bx, by + pad + high + gap, small, high), "undo", "", false, taste != 0, tip: "Как было")) taste = 0;
            if (taste != b.Taste) { b.Taste = taste; styleNew = true; sites.Redress(b); } return false;
        }
    }
}
