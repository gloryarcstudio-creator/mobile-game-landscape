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
            if (View.Sites.SuggestMove(b, out int i, out int j)) { SetHouse(i + 1, j + 1); float part = Mathf.Max(Mathf.Abs(i - b.I), Mathf.Abs(j - b.J)) > 6 ? 1 : .5f; Lay(Mathf.Lerp(b.I, i, part) + 1, Mathf.Lerp(b.J, j, part) + 1, Mathf.Clamp(Rig.dist, 20, 28)); return; }
            if (Ready(kind, Mathf.Clamp(Rig.dist, 20, 28))) return; if (sites != null) sites.GhostKind = null; Lay(b.I + 1, b.J + 1, Mathf.Min(Rig.dist, 24)); Toast("Рядом нет свободного места " + Side(kind) + ": расчистите деревья или выровняйте землю", false, 5.5f);
        }

        // step U849: a finger on the outline takes it along; anywhere else it moves the map, and a touch puts the outline there
        bool placeHeld; double placeX, placeZ;
        void PlaceHold(Vector2 pos)
        {
            placeHeld = false; dragAt = pos; if (sites == null || sites.GhostKind == null || !View.Pick(cam.ScreenPointToRay(pos), out double gx, out double gz)) return;
            float half = Construction.Big(placeKind) ? 2 : 1, y = Mathf.Max(View.Land.Heights[View.Land.Idx(placeI, placeJ)], 1.6f) * (float)LandShape.STEP; double cx = placeI + 1, cz = placeJ + 1; cx += TerraMath.Wdx(placeI + 1, placeJ + 1); cz += TerraMath.Wdz(placeI + 1, placeJ + 1);
            Vector2 foot = cam.WorldToScreenPoint(LandView.ToWorld(cx, y, cz)), top = cam.WorldToScreenPoint(LandView.ToWorld(cx, y + half * 1.3f, cz)), side = cam.WorldToScreenPoint(LandView.ToWorld(cx, y, cz) + cam.transform.right * half);
            float up = Mathf.Clamp01(Vector2.Dot(pos - foot, top - foot) / Mathf.Max(1, (top - foot).sqrMagnitude)); if ((pos - Vector2.Lerp(foot, top, up)).magnitude > Mathf.Max(34 * U, (side - foot).magnitude * 1.15f)) return;
            placeHeld = true; placeX = placeI + 1 - gx; placeZ = placeJ + 1 - gz; SoundView.Now?.Sounds.Cell();
        }

        void PlaceDrag(Vector2 pos)
        {
            dragAt = pos; if (!View.Pick(cam.ScreenPointToRay(pos), out double gx, out double gz)) { if (!Rig.GroundAt(pos, out var sea)) return; gx = sea.x; gz = sea.y; } int i = placeI, j = placeJ; SetHouse(gx + placeX, gz + placeZ); if (i != placeI || j != placeJ) SoundView.Now?.Sounds.Cell();
        }

        // step U850: a site that has hardly begun is called off at once, one at work after a second touch
        Building cancelB; float cancelArm;
        void CancelSite(Building b)
        {
            if (b.BuildSince > 0 && View.Sites.NowSeconds() - b.BuildSince > 10 && !(cancelB == b && Time.unscaledTime < cancelArm)) { cancelB = b; cancelArm = Time.unscaledTime + 4; bcardNext = 0; Toast("Материалы вернутся на склад, но стройку придётся начинать заново", false, 4); return; }
            cancelB = null; if (!View.Sites.Cancel(b)) return; if (!View.Sites.List.Contains(b)) selB = null; bcardNext = 0; View.Discovery.AfterChange(); View.SaveNow();
        }

        Building movedNow;      // step U898: the building as it stands since the last move; one whose place the residents made ready moves by itself
        // back to the building where it stands
        void StopMoving() { var b = placeMove; CancelPlace(); SetBuild(false); selB = b; }

        void MoveThere()
        {
            var now = View.Sites.Move(placeMove, placeI, placeJ); if (now == null) return; CancelPlace(); SetBuild(false); selB = now; SoundView.Now?.Sounds.Set(); View.Discovery.AfterChange(); View.SaveNow();
        }

        void DrawMoving(float u, float left, float right, float gap, ref float above)
        {
            bool put = sites.GhostKind != null, fits = put && (placeWhy.Length == 0 || placeWork != null); string name = Construction.DisplayName(placeMove); int stone = placeWork?.Stone ?? 0; string lack = placeWork != null ? View.Groundwork.Lack(placeWork) : "";      // step U898: the place is made ready first
            int a = OpBar(ref above, left, right, stone > 0 ? "Камень: " + stone : "Перенос бесплатный", lack != "", !put ? name + ": нажмите на новое место, нужна площадка\u00A0" + Side(placeKind) : !fits ? placeWhy : lack != "" ? lack : placeWork != null ? View.Groundwork.Words(placeWork) : name + ": место подходит", fits && lack == "", Pictured && stone > 0 ? Ask(0, 0, stone) : null, Pictured ? sites.Portrait(placeMove) : null, stone > 0 ? Buying(0, 0, stone) : 0);
            if (a == 1) StopMoving(); else if (a == 2) ConfirmPlace(); else if (a == 3) Bought(0, 0, stone); if (placeMove != null) Hint(placeWork != null && placeWork.Clear.Count > 0 ? "Пока место готовят, здание работает как обычно" : placeMove.Done ? "Здание встанет сразу. Уровень, жильцы и работники останутся с ним" : "Стройка не прервётся, время пойдёт дальше", left, right, gap, ref above);
        }
    }
}
