// Step U1209 «Новоселье»: a touch on the message of a housewarming (Core/Housewarming) takes the player there: the camera stands low before the new house while the ribbon is cut, the presents are given and the ring
// goes round, and comes back when they part. A touch comes back at once. The words are those of the landing (Runtime/LandingPanel).
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float FEASTNAME = 4.2f, STAYS = 3; bool feastOn; float feastFrom, feastLeft; Company feastSeat; Vector4 feastHome;

        bool ShowFeast()
        {
            var feast = View.Housewarming; if (feast == null || feast.House == null || feast.St == "off" || Shown || Rig.Walk != null || View.Photo || Reading || earthMode || clearMode || buildMode || pathMode || bridgeMode || stairMode || Works.Op != null || Placing) return false;
            Rig.Here(); feastHome = new Vector4(Rig.tx, Rig.tz, Rig.dist, Rig.yaw); feastOn = true; feastFrom = Time.unscaledTime; feastLeft = -1; HushStroll(); feastSeat = new Company { Tower = true, Perched = true, Aside = .34 };
            Rig.WalkWith(p => { feast.Middle(out double x, out double y, out double z, out double turn); feastSeat.Set(x, y, z, .92, y - .4, turn, 0, Time.deltaTime); p[0] = feastSeat.X; p[1] = feastSeat.Y; p[2] = feastSeat.Z; p[3] = turn; }, View.Open, feastSeat); return true;
        }
        void FeastTurn()
        {
            if (!feastOn) return; var feast = View.Housewarming; if (Rig.Walk == null) { feastOn = false; feastSeat = null; return; } if (feast.St != "off" && feast.St != "after") { feastLeft = -1; return; }
            if (feastLeft < 0) feastLeft = Time.unscaledTime; if (Time.unscaledTime - feastLeft > STAYS || feast.St == "off") EndFeast();
        }
        void EndFeast() { if (!feastOn) return; feastOn = false; feastSeat = null; if (Rig.Walk != null) Rig.WalkEnd(feastHome); }

        void DrawFeast(float u, float left, float right, float top, float bottom)
        {
            if (Event.current.type != EventType.Repaint) return; float now = Time.unscaledTime - feastFrom; var was = GUI.color; ShownStyles(u); float name = Mathf.Clamp01((now - 1.2f) / .8f) * Mathf.Clamp01((1.2f + FEASTNAME - now) / .8f);
            if (name > 0) Named("Новоселье", View.Housewarming.Whose, left, right, top + (bottom - top) * .03f, name, u); Skippable(left, right, bottom, Mathf.Clamp01((now - FEASTNAME) / .6f), u); GUI.color = was;
        }
    }
}
