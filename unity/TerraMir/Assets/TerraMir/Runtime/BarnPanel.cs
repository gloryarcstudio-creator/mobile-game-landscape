// Step U1221 (Core/Barnfriends): the player at the stable: an apple for the horse one stands before, hearts over its head, what is left until the next of them, and the names one can give the foal.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        public const string STABLEMATES = "TerraMir.Stablemates"; bool foalNames; static readonly System.DateTime SINCE = new System.DateTime(2020, 1, 1);
        public static int Daynumber() => Mathf.Max(0, (int)(System.DateTime.Now.Date - SINCE).TotalDays);
        void KeepMates() { PlayerPrefs.SetString(STABLEMATES, View.Stablemates.Saved); PlayerPrefs.Save(); }
        void OfferApple()
        {
            var home = View.AtHome; int k = showcase; if (home?.Barn == null || k < 0 || k > 2 || home.Barn.Horses[k].Fed >= 0 || !sites.Within(lookedIn, out var room, out _)) return; var h = home.Barn.Horses[k]; var eye = room.inverse.MultiplyPoint3x4(cam.transform.position);
            if (!View.Stablemates.Give(k, Daynumber(), out bool grew)) return; home.Feed(k, Stroll.Wrap(System.Math.Atan2(eye.x - h.U, -eye.z - h.W) - h.Rot)); View.Stablemates.Fresh = grew ? k : -1; homeSaysNext = 0; KeepMates();
        }
        // the hearts rise from its lips while it eats; as it lifts its head the new heart is there, and the bow or the wreath with it
        void Courting(float u)
        {
            var home = View.AtHome; var mates = View.Stablemates; if (home?.Barn == null) return; if (mates.Fresh >= 0 && Event.current.type == EventType.Layout) { var glad = home.Barn.Horses[mates.Fresh]; if (glad.Fed < 0 || glad.Fed >= HouseLife.GLAD) { int k = mates.Fresh, n = mates.Hearts(k); mates.Fresh = -1; homeSaysNext = 0; string who = SiteView.BARNNAMES[k]; Toast(n == Barnfriends.WREATH ? who + " теперь ваш лучший друг. На шее у лошади праздничный венок" : n == Barnfriends.BOW ? who + " вам доверяет. В гриве у лошади новые банты" : who + (n == 1 ? " узнаёт вас: первое сердечко" : " дружит с вами всё крепче: сердечек " + n + " из " + Barnfriends.HEARTS), false, 4); } }
            if (Event.current.type != EventType.Repaint) return; for (int k = 0; k < 3; k++)
            {
                var h = home.Barn.Horses[k]; if (h.Fed < .9 || !sites.Muzzle(lookedIn, k, out var at)) continue; var p = cam.WorldToScreenPoint(at + Vector3.up * .10f); if (p.z <= 0) continue; int n = mates.Fresh == k || mates.Shown(k) >= Barnfriends.HEARTS ? 8 : 5;
                for (int q = 0; q < n; q++) { float t = (float)h.Fed - .95f - q * (2.4f / n); if (t <= 0 || t >= 1.4f) continue; float s = (14 + 5 * (q % 3)) * u * Mathf.Min(1, t * 5), side = (q % 2 * 2 - 1) * (6 + 5 * (q % 3)) * u + Mathf.Sin(t * 4 + q) * 5 * u; Glyph(new Rect(p.x + side - s * .5f, Screen.height - p.y - t * 58 * u - s * .5f, s, s), "heart", false, Mathf.Clamp01((1.4f - t) * 2)); }
            }
        }
        // the row of hearts behind the name of a horse
        static float Heartsw(float u) => Barnfriends.HEARTS * 17 * u + 8 * u;
        void Heartrow(Rect r, float u) { if (Event.current.type != EventType.Repaint) return; int n = View.Stablemates.Shown(showcase); for (int q = 0; q < Barnfriends.HEARTS; q++) Glyph(new Rect(r.x + 8 * u + q * 17 * u, r.y + (r.height - 15 * u) * .5f, 15 * u, 15 * u), "heart", false, q < n ? 1 : .20f); }
        string Friendly()
        {
            var m = View.Stablemates; int k = showcase; string says = SiteView.Stabled(View.AtHome, k); if (k < 0 || k > 2) return says; int left = m.Left(k, Daynumber()), next = m.Next(k);
            return says + "\n" + (left == 0 ? "На сегодня яблок довольно, завтра можно угостить снова" : next == 0 ? "Лучший друг. Сегодня можно дать ещё " + Counted(left, "яблоко", "яблока", "яблок") : "До следующего сердечка: " + Counted(next, "яблоко", "яблока", "яблок"));
        }
        // the buttons over «Другой дом»; true: one of them was pressed
        bool BarnKeys(float right, float bottom, float w, float s, float u)
        {
            if (showcase < 0 || showcase > 2) { foalNames = false; return false; } var home = View.AtHome; int left = View.Stablemates.Left(showcase, Daynumber()); bool eats = home?.Barn != null && home.Barn.Horses[showcase].Fed >= 0; float y = bottom - 2 * s - 8 * u;
            if (Key(new Rect(right - w, y, w, s), "apple", left > 0 || eats ? "Угостить" : showcase == 1 ? "Сыт до завтра" : "Сыта до завтра", false, left > 0 && !eats)) { OfferApple(); return true; }
            if (showcase != 0) { foalNames = false; return false; } if (Key(new Rect(right - w, y - s - 8 * u, w, s), "horseshoe", "Имя жеребёнка", foalNames)) { foalNames = !foalNames; return true; } return false;
        }
        void FoalChips(float left, float right, float low, float u)
        {
            var mates = View.Stablemates; float wide = 104 * u, high = 36 * u, gap = 6 * u, pad = 8 * u; int per = Mathf.Clamp((int)((right - left - 2 * pad + gap) / (wide + gap)), 2, 6), rows = (Barnfriends.FOALS.Length + per - 1) / per; var panel = new Rect(left, low - rows * (high + gap) + gap - 2 * pad, per * (wide + gap) - gap + 2 * pad, rows * (high + gap) - gap + 2 * pad); drawn.Add(panel); IslandUI.Lay(panel, box);
            for (int k = 0; k < Barnfriends.FOALS.Length; k++) if (Button(new Rect(panel.x + pad + k % per * (wide + gap), panel.y + pad + k / per * (high + gap), wide, high), Barnfriends.FOALS[k], k == mates.Foal, true)) { mates.Call(k); KeepMates(); foalNames = false; homeSaysNext = 0; View.AtHome?.Hail(0); SoundView.Now?.Voice("Neigh"); Toast("Жеребёнок откликается: теперь его зовут " + mates.Foalname, false, 3); return; }
        }
    }
}
