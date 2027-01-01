// Step U1262: fishing from the player's own boat (Core/Boatcast): the key «Порыбачить» on a free trip, the camera that comes down from over the stern to the cane and the float and goes back again, the fish on the sea chart. Keys and «Улов»
// are those of Runtime/AnglingPanel.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        float rodTilt, rodNext; bool rodBites; Freesail.Fishground seaFish;

        // the look of the free trip g gives way to that of the fishing, as far as the camera has come
        void Rods(Boatcast c, float dt, float[] g)
        {
            creel?.Update(); bool on = c.Fishing != Angling.Bout.None; if (on)
            {
                c.Aimed(out double ax, out double ay, out double az, out double aw); bool first = angNear <= 0, up = c.Fishing == Angling.Bout.Show || c.Fishing == Angling.Bout.Toss; double k = first ? 1 : 1 - System.Math.Exp(-3.0 * dt), q = 1 - System.Math.Exp(-1.6 * dt), most = 1.1 * dt; angX += (ax - angX) * k; angY += (ay - angY) * k; angZ += (az - angZ) * k; angWide += (aw - angWide) * k; freeAbout = 0; raceHeld = freeTurns = false;
                if (c.Fishing != angLast) { if (first) angGoal = double.NaN; if (c.Fishing == Angling.Bout.Bite) creelOpen = false; angLast = c.Fishing; angLooks = 0; yardNext = 0; if (c.Fishing == Angling.Bout.Show) { if (c.Fresh) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Tap(); } }
                if (c.Caught != angCaught) { angCaught = c.Caught; PlayerPrefs.SetString(CAUGHT, c.Log.Saved); PlayerPrefs.Save(); }
                if ((angLooks -= dt) <= 0) { angLooks = .5f; angGoal = c.Watches(angGoal); } if (first) { sailYaw = angGoal; rodTilt = .24f; } sailYaw = Stroll.Wrap(sailYaw + System.Math.Max(-most, System.Math.Min(most, Stroll.Wrap(angGoal - sailYaw) * q))); rodTilt += ((up ? .10f : .24f) - rodTilt) * (float)q; c.Eye = sailYaw;
            }
            else angLast = Angling.Bout.None; angNear = Mathf.MoveTowards((float)angNear, on ? 1 : 0, dt * .8f); if (angNear <= 0) return; float e = Mathf.SmoothStep(0, 1, (float)angNear), far = (float)Company.Far((float)angWide), near = Mathf.Lerp(g[3] - g[7], .22f, e);
            g[0] = Mathf.Lerp(g[0], (float)angX, e); g[1] = Mathf.Lerp(g[1], (float)angY, e); g[2] = Mathf.Lerp(g[2], (float)angZ, e); g[3] = Mathf.Lerp(g[3], far, e); g[4] = Mathf.Lerp(g[4], rodTilt, e); g[5] = (float)Stroll.Wrap(g[5] + Stroll.Wrap(sailYaw + System.Math.PI - g[5]) * e); g[6] = Mathf.Lerp(g[6], 46, e); g[7] = g[3] - near; Rig.Lensing = Mathf.Lerp(.8f, .25f, e);
        }

        // while the boat sails or lies still; true: pressed
        bool RodKeys(Freesail c, float u, float left, float right, float bottom, float w, float s)
        {
            var rod = View.Boatcast; if (!rod.Crewed) { creelOpen = false; return false; } if (Time.unscaledTime > rodNext) { rodNext = Time.unscaledTime + .3f; rodBites = c.Bites != null; } float y = bottom - (beached ? 3 : 2) * s - (beached ? 16 : 8) * u;
            if (Key(new Rect(right - w, y, w, s), "angle", "Порыбачить", rodBites && !beached)) { creelOpen = false; if (rod.Takes1()) { SoundView.Now?.Sounds.Tap(); yardNext = 0; } else Toast("Здесь слишком мелко. Отплывём подальше", false, 3); return true; }
            if (rod.Log.Met == 0 || !Key(new Rect(right - w - 8 * u - s, y, s, s), "fish", "", creelOpen, true, false, "Улов")) return false; creelOpen = !creelOpen; SoundView.Now?.Sounds.Tap(); return true;
        }
        void DrawRod(Freesail c, float u, float left, float right, float top, float bottom, bool lays)
        {
            float s = 44 * u, w = 178 * u; AngleKeys(View.Boatcast, u, left, right, bottom, w, s, lays); var e = Event.current; if (e.type != EventType.MouseDown || !c.Angled1) return; foreach (var q in drawn) if (q.Contains(e.mousePosition)) return; if (View.Boatcast.Fishing == Angling.Bout.Bite) View.Boatcast.Strike(); e.Use();
        }

        // the sea chart: a small fish where the water seethes, as far as one has been there
        void Fishsigns(Freesail c, float u, Rect sheet, float shown)
        {
            var was = GUI.color; foreach (var q in c.Grounds) { if (!c.Charts(q)) continue; ChartArt.On(View.Land.W, View.Land.H, q.X, q.Z, out float a, out float b); float d = (q == seaFish ? 27 + 2 * Mathf.Sin(Time.unscaledTime * 5) : 22) * u; var at = new Vector2(sheet.x + a * sheet.width, sheet.y + b * sheet.height); float r = d * .62f; GUI.color = new Color(.98f, .96f, .88f, .92f * shown); GUI.DrawTexture(new Rect(at.x - r, at.y - r, 2 * r, 2 * r), Racedot); GUI.color = new Color(1, 1, 1, shown); Glyph(new Rect(at.x - d * .5f, at.y - d * .5f, d, d), "fish"); } GUI.color = was;
        }
        string Fishname(Freesail.Fishground q) { int k = Catch.Native(q.Land); return View.Boatcast.Log.Times[k] > 0 ? "Рыбное место: " + Freesail.Lowered(Catch.KINDS[k].Name) : "Рыбное место. Кто тут водится?"; }
    }
}
