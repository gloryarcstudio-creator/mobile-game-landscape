// Step U867: «Цвет» on a decoration's card (Core/Dyes): in the card's place comes a row of colours, and the decoration takes each at once, a fence all along. «Готово» goes back to the card; a
// touch on another decoration that can be painted goes on with that one.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        int dyeing = -1, dyeOf, dyeKey, dyeKeyC = -1; int[] dyes; bool dyeNew; string dyeName = "", dyeText = "";

        bool Dyeing(int c)
        {
            if (dyeing < 0) return false; int t = c >= 0 ? View.Land.Obj[c] : 0; if (!Dyes.Can(t) || View.Decor.Lifted >= 0) { StopDyeing(); return false; } if (dyeing != c || dyes == null || dyeOf != t) { if (dyeing != c) Dyed(); dyeing = c; dyeOf = t; dyes = Dyes.Choice(t); } return true;
        }
        void StopDyeing() { dyeing = -1; dyes = null; pcardNext = 0; Dyed(); }
        void Dyed() { if (dyeNew) { dyeNew = false; View.SaveNow(); } }

        void DrawDyeing(int c, float u, float left, float right, float gap, ref float above)
        {
            JournalStyles(u); Aim(u); int now = View.Land.Dye[c], own = Dyes.KINDS[dyeOf].Own, was = Dyes.Colour(now) is int k && k >= 0 ? k : own; float pad = 9 * u, row = 42 * u, name = W("Цвет"), done = W("Готово") + 14 * u, small = 46 * u;
            float bw = Mathf.Min(right - left, 680 * u), bh = 2 * pad + row, by = above - bh - 4 * u; var bar = new Rect(left, by, bw, bh); drawn.Add(bar); GUI.Box(bar, GUIContent.none, box);
            GUI.Label(new Rect(left + pad + 2 * u, by + pad, name, row), "Цвет", aimName); float x = left + pad + 2 * u + name, bx = bar.xMax - pad - done; int hit = Swatches(new Rect(x, by + pad, bx - gap - small - 10 * u - x, row), dyes, was, u);
            int next = hit < 0 ? now : hit == own ? 0 : System.Array.IndexOf(Dyes.COLOURS, hit) + 1; if (Key(new Rect(bx - gap - small, by + pad, small, row), "undo", "", false, now != 0, tip: "Прежний цвет")) next = 0;
            if (Button(new Rect(bx, by + pad, done, row), "Готово", true)) StopDyeing();
            if (next != now && Dyes.Paint(View.Land, c, next)) { SoundView.Now?.Sounds.Tap(); dyeNew = true; } pcardTop = by; pcardRight = left + bw; above = by - gap;
        }

        // the picture on the card is painted as well
        string DyedKey(string key, int c)
        {
            int k = c >= 0 && Dyes.Can(View.Land.Obj[c]) ? View.Land.Dye[c] : 0; if (k == 0) return key; if (dyeKeyC != c || dyeKey != k || dyeName != key) { dyeKeyC = c; dyeKey = k; dyeName = key; dyeText = key + "#" + k; } return dyeText;
        }
    }
}
