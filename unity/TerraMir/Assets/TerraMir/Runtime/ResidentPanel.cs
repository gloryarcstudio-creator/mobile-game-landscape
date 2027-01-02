// Step U716: the card of a touched resident or child in the campaign (Core/ResidentCard), like the card of a building: the face, the name, what they are doing, where they
// work and live, and a row of buttons. FaceCard is also the card of an animal (SightPanel). DrawPicked stays for older worlds.
using System.Collections.Generic;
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
            if (who == null || f != null && k < 0 || h != null && (h.B == null || !h.Ok) || selB != null || earthMode || clearMode || buildMode) { View.Picked = null; View.PickedKid = null; if (Rig.Follow != null && Rig.Follow != View.Touch) Rig.FollowOn(null); return; }
            if (Rig.Follow != null && Rig.Follow != who) Rig.FollowOn(null); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); bool with = Rig.Follow == who;
            if (rcard == null || rcardOf != who || Event.current.type == EventType.Layout && Time.unscaledTime >= rcardNext)
            {
                rcardOf = who; rcardNext = Time.unscaledTime + .4f;
                rcard = f != null ? ResidentCard.Of(k, f, View.Sites, View.Doings.Now(f), View.Walks.Home(f), with, View.Wishes != null ? View.Wishes.Now : null) : ResidentCard.Of(h, View.Doings.Kid(h), with, View.Kite != null && KiteDry && View.Kite.Can(h), View.Seeklife != null && View.Kite != null && View.Kite.Can(h));
            }
            var c = rcard; faceActs.Clear(); foreach (var a in c.Acts) faceActs.Add((a.Text, a.First)); In(Slot.Card, who, 0, 0, LIFT * u); int hit = FaceCard(u, left, right, gap, ref above, folkView == null ? null : f != null ? folkView.Face(k) : folkView.Face(h), "", c.Name, c.Line, c.Note); Out();
            if (hit == SHUT) { View.Picked = null; View.PickedKid = null; Rig.FollowOn(null); } else if (hit >= 0) { rcardNext = 0; Do(c.Acts[hit], f, k, h); }
        }

        // the face of a resident by name, null where there is none (step U845)
        Texture FaceOf(string name) { if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); for (int k = 0; folkView != null && k < View.Folk.People.Count; k++) if (Folk.Name(k) == name) return folkView.Face(k); return null; }

        // a card with a picture on the left (or a mark where there is none; null: no place for one), a name, two texts and faceActs for buttons: which one was pressed, −1: none
        const int SHUT = -2; readonly List<(string text, bool first)> faceActs = new List<(string, bool)>();
        int FaceCard(float u, float left, float right, float gap, ref float above, Texture tex, string mark, string name, string line, string note)
        {
            CardStyles(u); float pad = 8 * u, pic = mark == null ? 0 : 64 * u, cb = 40 * u, bw = Mathf.Min(right - left, 620 * u), tx = left + (pic > 0 ? pad + pic : 4 * u) + 10 * u, tw = left + bw - tx - pad - cb - gap, inner = bw - 2 * pad;
            float lh = bcardLine.CalcHeight(new GUIContent(line), tw), nh = note == "" ? 0 : bcardNote.CalcHeight(new GUIContent(note), tw), body = Mathf.Max(pic, 24 * u + lh + nh), x = 0; int rows = 1; foreach (var a in faceActs) { float w = Mathf.Min(inner, W(a.text)); if (x > 0 && x + w > inner) { rows++; x = 0; } x += w + gap; }
            float bh = pad + body + 4 * u + rows * (40 * u + gap) - gap + pad, by = above - bh - 4 * u, y = by + pad - 1 * u; var bar = new Rect(left, by, bw, bh); drawn.Add(bar); cardBox = bar; IslandUI.Lay(bar, box); var face = new Rect(left + pad, by + pad + (body - pic) * .5f, pic, pic);
            if (tex != null) GUI.DrawTexture(face, tex); else if (!string.IsNullOrEmpty(mark)) { GUI.Box(face, GUIContent.none, hintStyle); GUI.Label(face, mark, faceMark); }
            labelBold.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(tx, y, tw, Lettering.High(titleStyle, 22 * u)), name, titleStyle); y += 22 * u; GUI.Label(new Rect(tx, y, tw, lh), line, bcardLine); if (nh > 0) GUI.Label(new Rect(tx, y + lh, tw, nh), note, bcardNote);
            int hit = -1; if (Button(new Rect(left + bw - pad - cb, by + pad, cb, 40 * u), "×", false)) return SHUT;
            x = 0; y = by + pad + body + 4 * u;
            for (int n = 0; n < faceActs.Count; n++)
            {
                var a = faceActs[n]; float w = Mathf.Min(inner, W(a.text)); if (x > 0 && x + w > inner) { x = 0; y += 40 * u + gap; }
                if (Button(new Rect(left + pad + x, y, w, 40 * u), a.text, a.first)) { hit = n; break; } x += w + gap;
            }
            above = by - gap; return hit;
        }

        void Employ(int k, Building at) { if (!View.Folk.Employ(View.Folk.People[k], at, Construction.MaxW(at))) return; Toast(Folk.Name(k) + " теперь работает: " + Construction.DisplayName(at).ToLowerInvariant(), false); View.SaveNow(); }
        void Do(ResidentCard.Act a, Folk.Person f, int k, Kids.Kid h)
        {
            switch (a.What)
            {
                case ResidentCard.Do.Follow: if (Rig.Follow != null) Rig.FollowOn(null); else if (f != null) Rig.FollowOn(f); else Rig.FollowOn(h, () => new Vector2((float)h.X, (float)h.Z)); break;
                case ResidentCard.Do.Stroll: BeginStroll(f, h); break;      // step U875
                case ResidentCard.Do.Home: case ResidentCard.Do.Work: View.Picked = null; View.PickedKid = null; Rig.FollowOn(null); selB = a.At; Rig.FlyTo(a.At.I + 1, a.At.J + 1, Mathf.Min(Rig.dist, 22)); break;
                case ResidentCard.Do.Wish: ShowWish(); break;
                case ResidentCard.Do.Employ: Employ(k, a.At); break;
                case ResidentCard.Do.Kite: FlyKite(h); break;      // step U1239
                case ResidentCard.Do.Seek: PlaySeek(); break;      // step U1278
                case ResidentCard.Do.About: OpenLife(k, h); break;      // step U1212
                case ResidentCard.Do.Dismiss: if (View.Folk.Dismiss(f)) View.SaveNow(); break;
            }
        }
    }
}
