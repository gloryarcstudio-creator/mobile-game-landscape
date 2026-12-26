// Step U872 (Core/Framing): while a card lies on the land, what the camera goes to or goes after comes to the free part of the screen, and what has just been touched is brought out from under
// its own card, once. The player's finger stops it as any other glide. When the card is closed and the view has not been moved since, it goes back to where it was.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Rect cardBox; object besideWho; int besideCell = -1;      // where the card of this frame lies; whose it was when the view was last put right
        Vector3 besideFrom; int besideMoves = -1;                  // where the view was before, and Rig.Moves since

        void Beside()
        {
            if (Event.current.type != EventType.Repaint || !View.Sites.Campaign.Active) return;
            object who = selB != null ? selB : View.Picked != null ? View.Picked : View.PickedKid; var sight = View.Touch != null && View.Touch.K >= 0 ? View.Touch : null; int cell = who != null ? -1 : sight != null ? -2 - sight.K : View.PickedCell;
            bool same = who == besideWho && cell == besideCell; besideWho = who; besideCell = cell;
            if (cardBox.height <= 0 || who == null && cell == -1)
            {
                Rig.Spot = Vector2.zero; if (who == null && cell == -1) { if (besideMoves == Rig.Moves) Rig.FlyTo(besideFrom.x, besideFrom.y, besideFrom.z, true); besideMoves = -1; } return;
            }
            float u = U, top = 64 * u, right = rotL.width > 0 ? rotL.x : Screen.width; Framing.Free(Screen.width, Screen.height, cardBox.x, right, top, cardLow, cardBox.y, cardBox.xMax, out double sx, out double sy); Rig.Spot = new Vector2((float)sx, (float)sy);
            if (same || Rig.Flying || Rig.Follow != null) return;
            double x, z, y = double.NaN, half = .5; if (selB != null) { x = selB.I + 1; z = selB.J + 1; half = 1.1; } else if (View.Picked != null) { x = View.Picked.X; z = View.Picked.Z; } else if (View.PickedKid != null) { x = View.PickedKid.X; z = View.PickedKid.Z; }
            else if (sight != null) { x = sight.X; y = sight.Y; z = sight.Z; } else { x = cell % View.Land.W + .5; z = cell / View.Land.W + .5; }
            if (double.IsNaN(y)) y = View.Land.StandY(x, z) + half * .5; var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z)); if (p.z <= 0) return;
            float r = (float)half * Screen.height * .5f / (p.z * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad)); var stands = new Rect(p.x - r, Screen.height - p.y - r, 2 * r, 2 * r);
            if (!stands.Overlaps(cardBox) && (stands.center.x > cardRight || stands.y > cardLow)) return;
            if (besideMoves != Rig.Moves) besideFrom = new Vector3(Rig.Flat.x, Rig.Flat.y, Rig.dist); Rig.FlyTo((float)x, (float)z, Rig.dist); besideMoves = Rig.Moves;
        }
    }
}
