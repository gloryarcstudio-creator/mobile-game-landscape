// Step U857: while paths are laid, a row over the tools: of what (Core/Lanes), each with a piece of it as the ground will show it, and «Стереть». A finger that starts on a path goes on with it.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        int laneKind, laneFrom; bool laneRub;      // laneFrom: how much had been laid when the hint came; it goes with the first stroke
        Texture laneFlags, laneTiles;
        void LanePen() { if (!Pictured) return; paths.Kind = laneKind; paths.Rub = laneRub; }

        void DrawLanes(float left, float right, float gap, ref float above)
        {
            float u = U, h = 40 * u; GlyphStyles(u); if (laneTiles == null) { laneFlags = Resources.Load<Texture2D>("TerraMir/Textures/HeadlandPaving"); laneTiles = Resources.Load<Texture2D>("TerraMir/Textures/Lanes"); }
            float all = -gap; for (int k = 0; k < Lanes.NAMES.Length; k++) all += LaneW(Lanes.NAMES[k]) + gap; float rub = SideW("Стереть"); all += rub + gap; int rows = all > right - left ? 2 : 1; float x = left, y = above - rows * h - (rows - 1) * gap; above = y - gap;
            for (int k = 0; k < Lanes.NAMES.Length; k++)
            {
                float w = LaneW(Lanes.NAMES[k]); if (rows > 1 && x > left && x + w > right) { x = left; y += h + gap; }
                var r = new Rect(x, y, w, h); bool on = !laneRub && laneKind == k; drawn.Add(r); if (GUI.Button(r, Lanes.NAMES[k], on ? laneOn : lane)) { laneKind = k; laneRub = false; SoundView.Now?.Sounds.Tap(); }
                if (Event.current.type == EventType.Repaint) LanePiece(new Rect(r.x + 7 * u, r.y + 6 * u, 28 * u, 28 * u), k, u); x += w + gap;
            }
            if (rows > 1 && x > left && x + rub > right) { x = left; y += h + gap; } if (Key(new Rect(x, y, rub, h), "rub", "Стереть", laneRub)) { laneRub = !laneRub; laneFrom = paths.Changed; }
        }

        GUIStyle lane, laneOn; float laneU;
        float LaneW(string name)
        {
            float u = U; if (lane == null || laneU != u) { laneU = u; GUIStyle Of(GUIStyle from) { var s = new GUIStyle(from) { wordWrap = false }; s.padding = new RectOffset((int)(41 * u), (int)(12 * u), from.padding.top, from.padding.bottom); return s; } lane = Of(sideBtn); laneOn = Of(sideBtnOn); }
            return Mathf.Ceil(Mathf.Max(lane.CalcSize(new GUIContent(name)).x, laneOn.CalcSize(new GUIContent(name)).x) + 2 * u);
        }

        // a piece of the ground, about two thirds of a cell of it
        void LanePiece(Rect r, int kind, float u)
        {
            var was = GUI.color; GUI.color = Pale(1) * new Color(.36f, .27f, .18f, .9f); GUI.DrawTexture(new Rect(r.x - u, r.y - u, r.width + 2 * u, r.height + 2 * u), Texture2D.whiteTexture); GUI.color = was; var tex = kind == Lanes.FLAGS ? laneFlags : laneTiles; if (tex == null) return;
            GUI.BeginGroup(r); float tile = r.width * (kind == Lanes.FLAGS ? 1.7f : 1.9f), sheet = kind == Lanes.FLAGS ? tile : tile * 512 / 448 * 2; int col = kind == Lanes.FLAGS ? 0 : (kind - 1) % 2, row = kind == Lanes.FLAGS ? 0 : (kind - 1) / 2; float at = kind == Lanes.FLAGS ? 0 : tile * 32 / 448;
            GUI.DrawTexture(new Rect(-col * sheet / 2 - at, -row * sheet / 2 - at, sheet, sheet), tex); GUI.EndGroup();
        }
    }
}
