// Step U1211 (Core/Townalbum): when the photographs of the settlement's history are taken. Twice a second: the landing while the first five stand by the hall, the first housewarming while they dance; and of what stays as
// it is, the newest event without a photograph whose place the player has before them just now, by day and in dry weather. An old game gets its photographs little by little the same way.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    [DefaultExecutionOrder(30001)]                             // after NotebookView, which has the first word
    public sealed class TownalbumView : MonoBehaviour
    {
        const float EVERY = .5f, APART = 6; const double AROUND = 7, HIGHEST = 60;      // seconds between two photographs that can wait; how far from the middle of the view the place may be, and the camera from there
        public LandView View; float next = 2, rest; int caked; double was = -1;

        void LateUpdate()
        {
            if ((next -= Time.unscaledDeltaTime) > 0) return; next = EVERY; var album = AlbumView.Now; var ch = View != null ? View.Chronicle : null; if (album == null || ch == null || !ch.History || album.Taking >= 0) return;
            var boat = View.Landfall; if (boat != null && boat.First && boat.Gathered > 1.2 && !album.Has(Townalbum.LANDING) && !album.Gives(Townalbum.LANDING))
            {
                double x = 0, y = 0, z = 0; int n = 0; foreach (var r in boat.Riders) { Folk.Drawn(r.F, out double px, out double py, out double pz); x += px; y += py; z += pz; n++; }
                if (n > 2) { album.Take(Townalbum.Scene(Townalbum.LANDING, x / n, y / n + .30, z / n, 2.6, 0)); return; }
            }
            var feast = View.Housewarming; if (feast != null && feast.Dancing && feast.U > 1 && !album.Has(Townalbum.FEAST) && !album.Gives(Townalbum.FEAST)) { feast.Middle(out double x, out double y, out double z, out double turn); album.Take(Townalbum.Scene(Townalbum.FEAST, x, y, z, 3.0, turn)); return; }
            var cake = View.Birthday; if (cake != null && cake.St == "cake" && cake.U > 1.2 && cake.U < BirthdayFeast.BLOWS)      // step U1214: over the burning candles, for the history the first time and for the page of the one whose day it is each time
            {
                bool first = !album.Has(Townalbum.BIRTHDAY) && !album.Gives(Townalbum.BIRTHDAY); if (first || caked != cake.Count) { cake.Middle(out double x, out double y, out double z, out double turn); if (album.Take(Townalbum.Table(first ? Townalbum.BIRTHDAY : Townalbum.Own(cake.StarK, cake.StarKid), x, y + .05, z, 1.62, turn)) && !first) caked = cake.Count; return; }
            }
            if (Time.unscaledTime < rest || EveningView.Eve > .55 || View.Weather.Murk(.2)) return; var cam = Camera.main; if (cam == null) return; double cx = View.Tables.CamX, cz = View.Tables.CamZ, now = View.Folk.Journal != null ? View.Folk.Journal.PlayT : 0; if (View.Tables.CamDist > HIGHEST) return;
            for (int k = ch.List.Count - 1; k >= 0; k--)
            {
                var e = ch.List[k]; if (!Townalbum.Wants(e) || album.Has(e.Key) || album.Gives(e.Key) || e.T >= 0 && now < e.T + Townalbum.FRESH || !Townalbum.Of(ch, View.Land, View.Sites, e, out var s)) continue; if (TerraMath.JsHypot(s.X - cx, s.Z - cz) > AROUND + s.Wide * .3) continue;
                if (album.Take(s)) rest = Time.unscaledTime + APART; return;
            }
        }
    }
}
