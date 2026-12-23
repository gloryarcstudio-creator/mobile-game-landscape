// Step U716: the card of a touched resident or child in the campaign (Core/ResidentCard), like the card of a building: the face, the name, what they are doing, where they
// work and live, and a row of buttons. DrawPicked stays for older worlds.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        ResidentCard rcard; object rcardOf; float rcardNext; FolkView folkView;

        void DrawResident(float u, float left, float right, float gap, ref float above)
        {
            var f = View.Picked; if (f != null) View.PickedKid = null; var h = View.PickedKid; object who = f != null ? f : (object)h; int k = f != null ? View.Folk.People.IndexOf(f) : -1;
            if (who == null || f != null && k < 0 || h != null && (h.B == null || !h.Ok) || selB != null || earthMode || clearMode || buildMode) { View.Picked = null; View.PickedKid = null; if (Rig.Follow != null) Rig.FollowOn(null); return; }
            if (Rig.Follow != null && Rig.Follow != who) Rig.FollowOn(null); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); bool with = Rig.Follow == who;
            if (rcard == null || rcardOf != who || Event.current.type == EventType.Layout && Time.unscaledTime >= rcardNext)
            {
                rcardOf = who; rcardNext = Time.unscaledTime + .4f;
                rcard = f != null ? ResidentCard.Of(k, f, View.Sites, View.Doings.Now(f), View.Walks.Home(f), with, View.Wishes != null ? View.Wishes.Now : null) : ResidentCard.Of(h, View.Doings.Kid(h), with);
            }
            CardStyles(u); var c = rcard; var tex = folkView == null ? null : f != null ? folkView.Face(k) : folkView.Face(h); float pad = 8 * u, pic = 64 * u, cb = 40 * u, bw = Mathf.Min(right - left, 620 * u), tx = left + pad + pic + 10 * u, tw = left + bw - tx - pad - cb - gap, inner = bw - 2 * pad;
            float lh = bcardLine.CalcHeight(new GUIContent(c.Line), tw), nh = bcardNote.CalcHeight(new GUIContent(c.Note), tw), body = Mathf.Max(pic, 22 * u + lh + nh), x = 0; int rows = 1; foreach (var a in c.Acts) { float w = Mathf.Min(inner, W(a.Text)); if (x > 0 && x + w > inner) { rows++; x = 0; } x += w + gap; }
            float bh = pad + body + 4 * u + rows * (40 * u + gap) - gap + pad, by = above - bh, y = by + pad - 1 * u; var bar = new Rect(left, by, bw, bh); drawn.Add(bar); GUI.Box(bar, GUIContent.none, box); if (tex != null) GUI.DrawTexture(new Rect(left + pad, by + pad + (body - pic) * .5f, pic, pic), tex);
            labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(tx, y, tw, 22 * u), c.Name, labelBold); y += 22 * u; GUI.Label(new Rect(tx, y, tw, lh), c.Line, bcardLine); GUI.Label(new Rect(tx, y + lh, tw, nh), c.Note, bcardNote);
            if (Button(new Rect(left + bw - pad - cb, by + pad, cb, 40 * u), "×", false)) { View.Picked = null; View.PickedKid = null; Rig.FollowOn(null); return; }
            x = 0; y = by + pad + body + 4 * u;
            foreach (var a in c.Acts)
            {
                float w = Mathf.Min(inner, W(a.Text)); if (x > 0 && x + w > inner) { x = 0; y += 40 * u + gap; }
                if (Button(new Rect(left + pad + x, y, w, 40 * u), a.Text, a.First)) { rcardNext = 0; Do(a, f, k, h); break; } x += w + gap;
            }
            above = by - gap;
        }

        void Do(ResidentCard.Act a, Folk.Person f, int k, Kids.Kid h)
        {
            switch (a.What)
            {
                case ResidentCard.Do.Follow: if (Rig.Follow != null) Rig.FollowOn(null); else if (f != null) Rig.FollowOn(f); else Rig.FollowOn(h, () => new Vector2((float)h.X, (float)h.Z)); break;
                case ResidentCard.Do.Home: case ResidentCard.Do.Work: View.Picked = null; View.PickedKid = null; Rig.FollowOn(null); selB = a.At; Rig.FlyTo(a.At.I + 1, a.At.J + 1, Mathf.Min(Rig.dist, 22)); break;
                case ResidentCard.Do.Wish: ShowWish(); break;
                case ResidentCard.Do.Employ: if (View.Folk.Employ(f, a.At, Construction.MaxW(a.At))) { Toast(Folk.Name(k) + " теперь работает: " + Construction.DisplayName(a.At).ToLowerInvariant(), false); View.SaveNow(); } break;
                case ResidentCard.Do.Dismiss: if (View.Folk.Dismiss(f)) View.SaveNow(); break;
            }
        }
    }
}
