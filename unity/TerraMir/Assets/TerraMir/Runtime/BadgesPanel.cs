// Step U711: draws Core/Badges over the buildings while the map is looked at. A touch on the coins empties that till, and the sum rises from the roof; a touch on
// a clock opens the site's panel, where it can be sped up. A touch on the face of the one who asks
// opens their card with the wish, a touch on the ship's picture its goods. They stay away from the buttons and from each other, and from far off they are not drawn.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float BADGE_FAR = 48, SIGHT_FAR = 30; const string BADGES = "TerraMir.Badges";
        readonly List<Badge> badges = new List<Badge>(); readonly List<Rect> badgeHud = new List<Rect>(), badgeAt = new List<Rect>(); readonly List<(Vector3 at, string text, string glyph, float from)> rising = new List<(Vector3, string, string, float)>();
        float badgeNext; int badgeN; GUIStyle badgeText, badgeCoin, badgeSeal; float badgeU; bool? badgesOn;
        bool BadgesOn { get => badgesOn ??= PlayerPrefs.GetInt(BADGES, 1) != 0; set { badgesOn = value; PlayerPrefs.SetInt(BADGES, value ? 1 : 0); PlayerPrefs.Save(); } }

        // first of all in OnGUI, so that the buttons lie over them; what the last frame drew after them is the interface to stay clear of
        void DrawBadges(float u)
        {
            View.Signs = BadgesOn && View.Sites != null && View.Sites.Campaign.Active && !earthMode && !clearMode && !buildMode && Rig.dist <= BADGE_FAR;   // while something is placed the pin shows where
            badgeN = 0; if (!BadgesOn || View.IsArtPreview || earthMode || clearMode || buildMode || View.Decor.Lifted >= 0 || journalOpen || tradeOpen || shipOpen || decorOpen || shopOpen || stocksOpen || settingsOpen || sites == null) return;
            if (Time.unscaledTime >= badgeNext) { badgeNext = Time.unscaledTime + .25f; Badges.Fill(View.Sites, badges, View.Wishes?.Now, View.Folk, View.Ship); }
            if (badgeText == null || badgeU != u)
            {
                badgeU = u; badgeText = new GUIStyle(label) { fontSize = Mathf.RoundToInt(12 * u), font = Lettering.Strong, fontStyle = Lettering.Fat, alignment = TextAnchor.MiddleCenter, wordWrap = false }; badgeText.padding = new RectOffset(0, 0, 0, 0);
                badgeCoin = new GUIStyle(btnOn) { fontSize = Mathf.RoundToInt(13 * u), alignment = TextAnchor.MiddleCenter }; badgeCoin.padding = new RectOffset(Mathf.RoundToInt(20 * u), 0, 0, 0); IslandUI.Gold(badgeCoin);
                badgeSeal = new GUIStyle(badgeCoin); badgeSeal.padding = new RectOffset(0, 0, 0, 0);
            }
            badgeAt.Clear(); float now = Time.unscaledTime;
            if (Rig.dist <= BADGE_FAR) for (int k = 0; k < badges.Count; k++)
            {
                var b = badges[k]; if (b.B != null && b.B == selB || !SignAt(b, out var top)) continue; var p = cam.WorldToScreenPoint(top); if (p.z <= 0) continue;
                bool gain = b.Kind == Badge.Of.Coins || b.Kind == Badge.Of.Seals || b.Kind == Badge.Of.Gift, sight = b.Kind == Badge.Of.Sight; if (sight && Rig.dist > SIGHT_FAR || b.Place >= 0 && View.PickedCell == Old.Cell[b.Place]) continue; bool face = b.Kind == Badge.Of.Wish || b.Kind == Badge.Of.Ship; float w = face ? 50 * u : (sight ? 34 : b.Kind == Badge.Of.Seals ? 94 : b.Kind == Badge.Of.Gift ? 88 : gain ? 38 + 8 * b.Text.Length : b.Text.Length > 7 ? 86 : 60) * u, h = (face ? 50 : sight ? 34 : gain ? 28 : 26) * u; var r = new Rect(p.x - w / 2, Screen.height - p.y - h - (gain ? 2 * u * (1 + Mathf.Sin(now * 2.4f + k)) : 0), w, h);
                if (r.y < 6 * u && r.y > -60 * u) r.y = 6 * u;
                if (r.xMax < 0 || r.x > Screen.width || r.yMax < 0 || r.y > Screen.height || Meets(badgeHud, r)) continue; for (int n = 0; n < 3 && Meets(badgeAt, r); n++) r.y -= h + 2 * u; if (Meets(badgeAt, r) || Meets(badgeHud, r)) continue;      // step U924: nor half under the interface once it has made room for another
                badgeAt.Add(r); drawn.Add(r); badgeN++;
                if (face) { if (Portrait(b, r, u)) { TouchSign(b); badgeNext = 0; } continue; }
                if (sight) { bool look = GUI.Button(r, GUIContent.none, hintStyle); Glyph(new Rect(r.x + 5 * u, r.y + 5 * u, 24 * u, 24 * u), b.Pic); if (look) { SoundView.Now?.Sounds.Tap(); ToPlace(b.Place); break; } continue; }
                if (gain)
                {
                    bool hit = GUI.Button(r, b.Text, badgeCoin); Token(r, b.Kind == Badge.Of.Gift ? "gift" : b.Kind == Badge.Of.Seals ? "seal" : "coin", now * .3f + k * .37f, u); if (!hit) continue;
                    if (b.Kind == Badge.Of.Gift) { SoundView.Now?.Sounds.Tap(); ToPlace(b.Place); } else { Gain(b, top); badgeNext = 0; } break;
                }
                GUI.Box(r, GUIContent.none, hintStyle); GUI.Label(new Rect(r.x, r.y + 1 * u, w, 17 * u), b.Text, badgeText); Bar(new Rect(r.x + 7 * u, r.yMax - 7 * u, w - 14 * u, 4 * u), (float)b.Part); if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { if (b.Place >= 0) ToPlace(b.Place); else selB = b.B; break; }
            }
            for (int k = rising.Count - 1; k >= 0; k--)
            {
                float t = (now - rising[k].from) / (rising[k].glyph != null ? 1.6f : 1.1f); if (t >= 1) { rising.RemoveAt(k); continue; } var p = cam.WorldToScreenPoint(rising[k].at); if (p.z <= 0) continue;
                var was = GUI.color; GUI.color = new Color(1, 1, 1, 1 - t * t);
                if (rising[k].glyph != null)   // step U732: what a resident has brought, on a small plate
                {
                    GlyphStyles(u); Tones(u); float w = 36 * u + PriceW(rising[k].text); var r = new Rect(p.x - w * .5f, Screen.height - p.y - (26 + 40 * t) * u, w, 26 * u); if (Rig.dist <= BADGE_FAR && !Meets(badgeHud, r)) { GUI.Box(r, GUIContent.none, hintStyle); if (Event.current.type == EventType.Repaint) Glyph(new Rect(r.x + 5 * u, r.y + 3 * u, COIN * u, COIN * u), rising[k].glyph, false, 1 - t * t); GUI.Label(new Rect(r.x + 28 * u, r.y, w, r.height), rising[k].text, tones[0]); }
                    GUI.color = was; continue;
                }
                GUI.Label(new Rect(p.x - 60 * u, Screen.height - p.y - (30 + 46 * t) * u, 120 * u, 24 * u), rising[k].text, badgeSeal); GUI.color = was;
            }
        }
        // Step U1087: what waits there stands out over the left edge of its plate and gives a hop now and then; the small pale coin on the gold plate was hardly seen
        void Token(Rect r, string glyph, float beat, float u)
        {
            beat -= Mathf.Floor(beat); float hop = Mathf.Max(0, Mathf.Sin(beat * 28)) * Mathf.Clamp01(1 - beat * 4.4f), size = 33 * u; Glyph(new Rect(r.x - 9 * u, r.center.y - size * .5f - (1 + 5 * hop) * u, size, size), glyph);
        }
        static bool Meets(List<Rect> rects, Rect r) { foreach (var q in rects) if (q.Overlaps(r)) return true; return false; }

        // over the roof, or over the mast of the ship at the pier
        bool SignAt(Badge b, out Vector3 top)
        {
            if (b.Place >= 0) return OldSign(b, out top); if (b.B != null) return sites.Above(b.B, out top); var s = View.Ship; top = default; if (s == null || s.St != "dock") return false;
            top = LandView.ToWorld(s.X + TerraMath.Wdx(s.X, s.Z), LandShape.WATER + 1.7, s.Z + TerraMath.Wdz(s.X, s.Z)); return true;
        }

        // a face, or a picture, in a golden frame
        bool Portrait(Badge b, Rect r, float u)
        {
            if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>(); var tex = b.Who >= 0 && folkView != null ? folkView.Face(b.Who) : AnyPicture(b.Pic); if (tex == null) return false;      // no empty frame while the picture is being made
            bool hit = GUI.Button(r, GUIContent.none, badgeSeal); var inside = new Rect(r.x + 4 * u, r.y + 4 * u, r.width - 8 * u, r.height - 8 * u); GUI.Box(inside, GUIContent.none, hintStyle);
            GUI.DrawTexture(inside, tex); return hit;
        }

        void TouchSign(Badge b)
        {
            SoundView.Now?.Sounds.Tap(); selB = null; View.PickedKid = null;
            if (b.Kind == Badge.Of.Ship) { View.Picked = null; shipOpen = true; } else if (b.Who >= 0) { View.Picked = View.Folk.People[b.Who]; rcardNext = 0; } else ShowWish();
        }

        // Step U732: a resident puts something into the store (the page's floatText): the picture and «+2» rise over their head, and the number on top gives a jump
        readonly Dictionary<string, float> jumps = new Dictionary<string, float>();
        void Brought(Folk.Person f, string what, int n)
        {
            if (f == null || n <= 0 || !Pictured) return; Folk.Drawn(f, out double x, out double y, out double z); Rise(LandView.ToWorld(x, y + 1.1, z), n, what);
        }
        void Rise(Vector3 at, int n, string what)
        {
            jumps[what] = Time.unscaledTime; if (!BadgesOn) return; for (int k = rising.Count - 1; k >= 0; k--) if (Time.unscaledTime - rising[k].from > 1.6f) rising.RemoveAt(k);
            if (rising.Count >= 12) rising.RemoveAt(0); rising.Add((at, "+" + Num(n), what, Time.unscaledTime));
        }

        void Gain(Badge b, Vector3 top)
        {
            int got = b.Kind == Badge.Of.Coins ? View.Sites.Campaign.Collect(b.B) : View.Sites.CollectSeals(); if (got <= 0) return;
            if (Pictured) Rise(top, got, b.Kind == Badge.Of.Coins ? "coin" : "seal"); else rising.Add((top, b.Kind == Badge.Of.Coins ? "+" + got + " " + IslandCampaign.CoinWord(got) : b.Text, null, Time.unscaledTime)); SoundView.Now?.Sounds.Tap(); View.SaveNow();
        }
    }
}
