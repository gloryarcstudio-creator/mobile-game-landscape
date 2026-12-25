// Step U856: «Покрасить» on a building's card (Core/Paintwork): in the card's place come two rows of colours, for the walls and for the roof, and the building takes each at once. A touch on
// another house goes on with that one; a touch beside them, or «Готово», ends it.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        static readonly object paintSlot = new object(); static readonly System.Random paintLuck = new System.Random();
        bool painting, paintNew; Building paintOf; Paintwork.Plan paintPlan; int[] paintWalls, paintRoofs;

        void StartPainting(Building b)
        {
            if (sites == null || sites.Paint(b) == null) return; painting = true; paintOf = null; if (Painting()) Rig.FlyTo(b.I + 1, b.J + 1, Mathf.Clamp(Rig.dist, 11, 15));
        }
        void StopPainting() { painting = false; paintOf = null; bcardNext = 0; Painted(); }
        void Painted() { if (paintNew) { paintNew = false; View.SaveNow(); } }

        // is the chosen building being painted; another one that can be painted takes its place
        bool Painting()
        {
            if (!painting) return false; if (selB != null && selB == paintOf && selB.Done) return true; var plan = selB != null && sites != null ? sites.Paint(selB) : null; if (plan == null) { StopPainting(); return false; }
            Painted(); paintOf = selB; paintPlan = plan; paintWalls = Paintwork.Choice(plan.Wall, Paintwork.WALLS); paintRoofs = Paintwork.Choice(plan.Roof, Paintwork.ROOFS); return true;
        }

        void DrawPainting(float u, float left, float right, float gap, ref float above)
        {
            var b = paintOf; JournalStyles(u); Aim(u); bool flat = paintPlan.Trim; string over = flat ? "Ставни" : "Крыша"; float pad = 9 * u, row = 42 * u, name = 62 * u, done = W("Готово") + 14 * u, small = 46 * u, side = Mathf.Max(done, 2 * small + gap);
            int rows = (paintWalls != null ? 1 : 0) + (paintRoofs != null ? 1 : 0); float bw = Mathf.Min(right - left, 680 * u), bh = 2 * pad + 2 * row, by = above - bh - 4 * u, room = bw - 2 * pad - name - side - 10 * u; var bar = new Rect(left, by, bw, bh); drawn.Add(bar); cardBox = bar; GUI.Box(bar, GUIContent.none, box);
            float x = left + pad + 2 * u, y = by + pad + (rows < 2 ? row * .5f : 0); int wall = b.Wall, roof = b.Roof;
            if (paintWalls != null) { GUI.Label(new Rect(x, y, name, row), "Стены", aimName); int c = Swatches(new Rect(x + name, y, room, row), paintWalls, Now(paintPlan.Wall, Paintwork.WALLS, wall), u); if (c >= 0) wall = c == paintPlan.Wall ? 0 : System.Array.IndexOf(Paintwork.WALLS, c) + 1; y += row; }
            if (paintRoofs != null) { GUI.Label(new Rect(x, y, name, row), over, aimName); int c = Swatches(new Rect(x + name, y, room, row), paintRoofs, Now(paintPlan.Roof, Paintwork.ROOFS, roof), u); if (c >= 0) roof = c == paintPlan.Roof ? 0 : System.Array.IndexOf(Paintwork.ROOFS, c) + 1; }
            float bx = bar.xMax - pad - side, wide = (side - gap) * .5f, high = row - gap * .5f; if (Key(new Rect(bx, by + pad, wide, high), "dice", "", tip: "Случайные цвета")) { Paintwork.Chance(paintPlan, b, paintLuck); wall = b.Wall; roof = b.Roof; paintNew = true; b.Pop = .55; }
            if (Key(new Rect(bx + wide + gap, by + pad, wide, high), "undo", "", false, wall != 0 || roof != 0, tip: "Прежние цвета")) wall = roof = 0;
            if (Button(new Rect(bx, by + pad + row + gap * .5f, side, high), "Готово", true)) StopPainting();
            if (wall != b.Wall || roof != b.Roof) { b.Wall = wall; b.Roof = roof; b.Pop = .55; paintNew = true; }      // a little jump, as when it was finished
            above = by - gap;
        }
        static int Now(int own, int[] all, int k) => Paintwork.Colour(all, k) is int c && c >= 0 ? c : own;
    }
}
