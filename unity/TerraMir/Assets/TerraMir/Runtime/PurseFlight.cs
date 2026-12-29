// Step U1087: a press that brings coins (a till, all tills, a prize) sends them from the finger to the purse (Core/CoinFlight). Whatever button it was: the store is looked at after every press.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        struct Flown { public Vector2 From; public int Sum, In; public float Start, Asked; }
        readonly List<Flown> flown = new List<Flown>(); int purseWas = -1; float purseSeen = -9; Vector2 purseAt;
        const float WAITS = 3;      // so long they wait for a sheet that hides the purse to close

        // coins still on their way: the purse does not count them yet
        int Aloft { get { int n = 0; foreach (var f in flown) n += f.Sum - f.In; return n; } }

        // the last thing in OnGUI
        void PurseFlights(float u)
        {
            if (View.Stock == null || !Pictured) return; int has = View.Stock.Coins; var what = Event.current.type; float now = Time.unscaledTime;
            if (purseWas >= 0 && has - purseWas >= 4 && (what == EventType.Used || what == EventType.MouseUp) && purseSeen > 0) { if (flown.Count > 3) flown.Clear(); flown.Add(new Flown { From = Event.current.mousePosition, Sum = has - purseWas, Start = now, Asked = now }); }
            purseWas = has; if (what != EventType.Repaint || flown.Count == 0) return;
            bool seen = now - purseSeen < .2f; Texture2D tex = null;
            for (int i = flown.Count - 1; i >= 0; i--)
            {
                var f = flown[i]; if (!seen) { if (now - f.Asked > WAITS) flown.RemoveAt(i); else if (f.In == 0) { f.Start = now; flown[i] = f; } continue; }
                float t = now - f.Start; int n = CoinFlight.Count(f.Sum), sum = 0;
                for (int k = 0; k < n; k++)
                {
                    if (CoinFlight.There(t, k)) { sum += CoinFlight.Share(f.Sum, k); continue; }
                    if (!CoinFlight.At(t, k, f.From.x, f.From.y, purseAt.x, purseAt.y, u, out double x, out double y, out double big, out double wide)) continue;
                    if (tex == null) tex = IslandUI.Glyph("coin", Mathf.RoundToInt(28 * u), false); if (tex == null) continue; float h = 24 * u * (float)big, w = h * (float)wide; GUI.DrawTexture(new Rect((float)x - w * .5f, (float)y - h * .5f, w, h), tex);
                }
                if (sum > f.In) { f.In = sum; jumps["coin"] = now; SoundView.Now?.Sounds.Coin(); flown[i] = f; }
                if (sum >= f.Sum) flown.RemoveAt(i);
            }
        }
    }
}
