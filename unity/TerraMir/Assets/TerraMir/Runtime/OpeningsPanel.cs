// Step U839: what has just become possible to build (Core/Openings): under the message the buildings themselves, in the menu a mark on their cards, and their number
// on «Стройка» and on the tab they are in, until they have been seen.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        string menuAim; readonly List<string> cardsSeen = new List<string>();

        // the menu with the card of a building in view
        void OpenMenu(string kind) { SetEarth(false); clearMode = false; selB = null; SetBuild(true); CancelPlace(); SetPath(false); SetBridge(false); SetStair(false); SetMove(false); decorKind = null; buildTab = TabFor(kind); menuAim = kind; }
        void AimMenu(float all, float wide, float cw, float gap)
        {
            if (menuAim == null) return; int at = 0; bool there = false; foreach (var kind in Construction.Menu) { if (kind == menuAim) { there = Offered(kind); break; } if (Offered(kind)) at++; }
            if (there) cardScroll.x = Mathf.Clamp(at * (cw + gap) + cw * .5f - wide * .5f, 0, Mathf.Max(0, all - wide)); menuAim = null;
        }

        int NewIn(BuildTab? tab) { var o = View.Openings; if (o == null || o.New.Count == 0) return 0; int n = 0; foreach (string kind in o.New) if ((tab == null || TabFor(kind) == tab) && View.Sites.LockReason(kind).Length == 0) n++; return n; }
        void NewCount(Rect on, int n, float u) { if (n == 0) return; DecorStyles(u); GUI.Label(new Rect(on.xMax - 19 * u, on.y - 5 * u, 24 * u, 22 * u), Num(n), decorNew); }

        // on a card; what was in view is no longer new once the menu or the tab is left
        void NewTag(string kind, Rect card, float u)
        {
            var o = View.Openings; if (o == null || !o.New.Contains(kind)) return; DecorStyles(u); GUI.Box(new Rect(card.x + 5 * u, card.y + 5 * u, 50 * u, 20 * u), "новое", decorNew); if (Event.current.type == EventType.Repaint && !cardsSeen.Contains(kind)) cardsSeen.Add(kind);
        }
        void SeenNew() { if (cardsSeen.Count == 0) return; foreach (string kind in cardsSeen) View.Openings?.New.Remove(kind); cardsSeen.Clear(); }

        void OpenedPrint(Rect plate, float u)
        {
            var o = View.Openings; if (o == null || o.Told.Count == 0 || toastMsg != o.Message || sites == null || buildMode) return; int n = Mathf.Min(3, o.Told.Count); float side = 84 * u, gap = 8 * u, x = plate.center.x - (n * side + (n - 1) * gap) / 2;
            for (int k = 0; k < n; k++, x += side + gap)
            {
                var r = new Rect(x, plate.yMax + 8 * u, side, side); drawn.Add(r); GUI.Box(r, GUIContent.none, hintStyle); var pic = sites.Preview(o.Told[k]); if (pic != null) GUI.DrawTexture(new Rect(r.x + 5 * u, r.y + 5 * u, side - 10 * u, side - 10 * u), pic, ScaleMode.ScaleToFit, true);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { SoundView.Now?.Sounds.Tap(); toastUntil = 0; ClosePlace(); View.Picked = null; View.PickedKid = null; OpenMenu(o.Told[k]); return; }
            }
        }
    }
}
