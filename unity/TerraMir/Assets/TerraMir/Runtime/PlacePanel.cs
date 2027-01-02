// Step U722: a touch on a tree, a boulder, a bush or a decoration opens its card (Core/PlaceCard). A decoration to be moved is put where the next touch falls, or drawn
// there by the finger.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float PLACE = 24; const string CARRY = "Коснитесь нового места или ведите украшение пальцем. Это бесплатно.";
        int touchedC = -1, carry = -1; PlaceCard pcard; int pcardOf = -1; float pcardNext;

        // the thing on a cell nearest to the finger, or −1; d: how far, px²
        int PlaceNear(Vector2 screen, out float d)
        {
            int best = -1; float bd = PLACE * U * PLACE * U; var land = View.Land;
            for (int c = 0; c < land.N; c++)
            {
                int k = land.Obj[c]; if (k == 0 || View.Lands.Hidden(c)) continue; var (x, z) = Flora.Foot(land, c);
                var p = cam.WorldToScreenPoint(LandView.ToWorld(x, land.CurY[c] + PlaceCard.Up(k), z)); if (p.z <= 0) continue;
                float q = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (q < bd) { bd = q; best = c; }
            }
            d = bd; return best;
        }

        void DrawPlace(float u, float left, float right, float gap, ref float above)
        {
            int c = View.PickedCell; if (c < 0) return;
            if (selB != null || View.Picked != null || View.PickedKid != null || View.Touch != null && View.Touch.K >= 0 || earthMode || clearMode || buildMode) { ClosePlace(); return; }
            if (pcardOf != c || Event.current.type == EventType.Layout && Time.unscaledTime >= pcardNext) { pcardOf = c; pcardNext = Time.unscaledTime + .4f; var now = View.Decor.Lifted == c ? pcard : PlaceCard.Of(c, View.Land, View.Folk, View.Decor, View.Sites, View.Beds, View.Berrylife != null && !double.IsNaN(View.Berrylife.Side(c)), View.Vernissage != null && View.Land.Obj[c] == Folk.T_EASEL && Book1.At(c) != null); if (now == null) { ClosePlace(); return; } pcard = now; }
            if (pcard == null) return; if (Dyeing(c)) { In(Slot.Card, "dye", c, 0, LIFT * u); DrawDyeing(c, u, left, right, gap, ref above); Out(); return; }
            var p = pcard; bool moving = carry == c; faceActs.Clear(); if (moving) faceActs.Add(("Не переставлять", false)); else foreach (var a in p.Acts) faceActs.Add((a.Text, a.First));
            In(Slot.Card, "place", c, 0, LIFT * u); int hit = FaceCard(u, left, right, gap, ref above, p.Pic != "" ? AnyPicture(DyedKey(p.Pic, c)) : null, p.Pic != "" ? "" : null, p.Name, moving ? CARRY : p.Line, moving ? "" : p.Note); Out();
            if (hit == SHUT) ClosePlace(); else if (moving && hit >= 0) carry = -1; else if (hit >= 0) Do(p.Acts[hit].What, c);
        }

        void Do(PlaceCard.Do what, int c)
        {
            pcardNext = 0; if (Old != null && DoPlace(what, Old.At(c))) return;
            switch (what)
            {
                case PlaceCard.Do.Mark: case PlaceCard.Do.Unmark: SoundView.Now?.Sounds.Tap(); View.Folk.ToggleMark(c); break;
                case PlaceCard.Do.Move: carry = c; break;
                case PlaceCard.Do.Honey: PlayHoney(c); break;      // step U1273
                case PlaceCard.Do.Pick: PlayBerries(c); break;      // step U1264
                case PlaceCard.Do.Make: SitAtWheel(c); break;      // step U1234
                case PlaceCard.Do.Show: PlayShow(c); break;      // step U1287
                case PlaceCard.Do.Paint: PlayArt(c); break;      // step U1283
                case PlaceCard.Do.Plant: TendBed(c); break;      // step U1238
                case PlaceCard.Do.Turn: if (View.Decor.Turn(c)) { SoundView.Now?.Sounds.Set(); Uncover(c); View.SaveNow(); } break;      // step U862
                case PlaceCard.Do.Remove: if (View.Decor.Remove(c)) { ClosePlace(); View.SaveNow(); } break;
                case PlaceCard.Do.More:
                    string k = pcard.Pic; ClosePlace(); SetBuild(true); CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); SetMove(false); buildTab = BuildTab.Paths; decorKind = k; View.Decor.Way = View.Land.Turned[c]; View.Decor.Dye = View.Land.Dye[c]; View.Decor.WayOf = k; break;
                case PlaceCard.Do.Dye: dyeing = c; Rig.FlyTo(c % View.Land.W + .5f, c / View.Land.W + .5f, Mathf.Clamp(Rig.dist, 8, 13)); break;      // step U867: from near, as with a house
            }
        }

        // step U862: what is being turned must be seen: from under its own card, or from the edge of the screen, the view brings it up
        void Uncover(int c)
        {
            float x = c % View.Land.W + .5f, z = c / View.Land.W + .5f; var p = cam.WorldToScreenPoint(LandView.ToWorld(x, View.Land.CurY[c], z));
            float y = Screen.height - p.y, edge = 60 * U;
            if (y > cardBox.y - 12 * U && p.x < cardBox.xMax + 24 * U || y < 90 * U || y > Screen.height - edge || p.x < edge || p.x > Screen.width - edge) Rig.FlyTo(x, z, Mathf.Clamp(Rig.dist, 14, 24));
        }

        // the finger is put down while a decoration waits to be moved: it is lifted to the finger, wherever it stood
        bool Carry(Vector2 pos)
        {
            if (carry < 0 || View.PickedCell != carry || !View.Decor.Lift(carry)) { carry = -1; return false; } dragOff = Vector2.zero; DragMove(pos); return true;
        }

        // and lifted: the card stays with it on its new place
        void Dropped(bool normal)
        {
            int to = View.Decor.Over; bool done = View.Decor.Drop(normal); if (carry < 0) return; pcardNext = 0; if (!done) return; carry = -1; View.PickedCell = to; View.SaveNow();
        }

        bool ClosePlace() { bool was = View.PickedCell >= 0; View.PickedCell = pcardOf = carry = dyeing = -1; pcard = null; return was; }
    }
}
