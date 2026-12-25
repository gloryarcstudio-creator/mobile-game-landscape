// Step U847: a finished building is taken to another place (Core/Construction.Move). «Перенести» on its card opens the same outline as for a new building, without a price and without waiting.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        void StartMoving(Building b)
        {
            string why = Construction.MoveRefusal(b); if (why != "") { Toast(why, true); return; } string kind = Construction.KindOf(b);
            SetEarth(false); clearMode = false; selB = null; SetBuild(true); CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); decorKind = null; SetMove(false); buildTab = TabFor(kind); placeKind = kind; placeMove = b; placeWhy = "";
            if (View.Sites.SuggestMove(b, out int i, out int j)) { SetHouse(i + 1, j + 1); Lay((b.I + i) / 2f + 1, (b.J + j) / 2f + 1, Mathf.Clamp(Rig.dist, 20, 28)); return; }
            if (sites != null) sites.GhostKind = null; Lay(b.I + 1, b.J + 1, Mathf.Min(Rig.dist, 24)); Toast("Рядом нет свободного места " + Side(kind) + ": расчистите деревья или выровняйте землю", false, 5.5f);
        }

        // back to the building where it stands
        void StopMoving() { var b = placeMove; CancelPlace(); SetBuild(false); selB = b; }

        void MoveThere()
        {
            var now = View.Sites.Move(placeMove, placeI, placeJ); if (now == null) return; CancelPlace(); SetBuild(false); selB = now; SoundView.Now?.Sounds.Set(); View.Discovery.AfterChange(); View.SaveNow();
        }

        void DrawMoving(float u, float left, float right, float gap, ref float above)
        {
            bool put = sites.GhostKind != null, fits = put && placeWhy.Length == 0; string name = Construction.DisplayName(placeMove);
            int a = OpBar(ref above, left, right, "Перенос бесплатный", false, !put ? name + ": нажмите на новое место, нужна площадка\u00A0" + Side(placeKind) : fits ? name + ": место подходит" : placeWhy, fits, null, Pictured ? sites.Preview(placeKind) : null);
            if (a == 1) StopMoving(); else if (a == 2) ConfirmPlace(); if (placeMove != null) Hint("Здание встанет сразу. Уровень, жильцы и работники останутся с ним", left, right, gap, ref above);
        }
    }
}
