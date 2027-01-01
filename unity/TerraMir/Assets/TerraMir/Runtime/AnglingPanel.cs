// Step U1232: fishing from the boat of the trip (Core/Angling). «Порыбачить» stops the boat; the camera comes close to the one with the cane and the float. When the float goes under, «Подсекай!» or a touch anywhere strikes. What
// is caught hangs on the line before the camera with its name and length; «Улов» shows all kinds: those not met yet as shadows.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        public const string CAUGHT = "TerraMir.Catch"; double angNear, angX, angY, angZ, angWide, angGoal = double.NaN; float angLooks; int angCaught; Angling.Bout angLast; bool creelOpen; Creel creel;

        void BeginAngling(Angling c) { c.Log = Catch.Read(PlayerPrefs.GetString(CAUGHT, "")); angNear = 0; angCaught = c.Caught; angLast = Angling.Bout.None; creelOpen = false; }
        void EndAngling() { creelOpen = false; creel?.Destroy(); creel = null; }

        // where the camera looks: at the boat; while somebody fishes at the cane and the float, or at what hangs on the line
        void Anglers(Angling c, double bx, double by, double bz, double far, float dt, out double x, out double y, out double z, out double wide)
        {
            creel?.Update(); bool on = c.Fishing != Angling.Bout.None; if (on)
            {
                c.Aimed(out double ax, out double ay, out double az, out double aw); double k = angNear <= 0 ? 1 : 1 - System.Math.Exp(-3.0 * dt); angX += (ax - angX) * k; angY += (ay - angY) * k; angZ += (az - angZ) * k; angWide += (aw - angWide) * k;
            }
            angNear = Mathf.MoveTowards((float)angNear, on ? 1 : 0, dt * .9f); double e = Mathf.SmoothStep(0, 1, (float)angNear); x = bx + (angX - bx) * e; y = by + (angY - by) * e; z = bz + (angZ - bz) * e; wide = far + (angWide - far) * e; if (angNear <= 0) { x = bx; y = by; z = bz; wide = far; }
        }
        // from which side, and what happens there
        void Watching(Angling c, float dt)
        {
            if (c.Fishing != angLast) { if (c.Fishing == Angling.Bout.Rise) angGoal = double.NaN; if (c.Fishing == Angling.Bout.Bite) creelOpen = false; angLast = c.Fishing; angLooks = 0; yardNext = 0; if (c.Fishing == Angling.Bout.Show) { if (c.Fresh) SoundView.Now?.Sounds.Found(); else SoundView.Now?.Sounds.Tap(); } }
            if (c.Caught != angCaught) { angCaught = c.Caught; PlayerPrefs.SetString(CAUGHT, c.Log.Saved); PlayerPrefs.Save(); } sailSight = null; sailAsks = 3; if (sailLooks > 0) { sailYaw = Rig.Walk.Yaw; return; }
            if ((angLooks -= dt) <= 0) { angLooks = .5f; angGoal = c.Watches(angGoal); } bool up = c.Fishing == Angling.Bout.Show || c.Fishing == Angling.Bout.Toss; double tilt = up ? .10 : .24, k = 1 - System.Math.Exp(-1.6 * dt), most = 1.1 * dt, turn = Stroll.Wrap(angGoal - sailYaw); sailYaw = Stroll.Wrap(sailYaw + System.Math.Max(-most, System.Math.Min(most, turn * k))); Rig.Walk.Turn(Stroll.Wrap(sailYaw - Rig.Walk.Yaw), (tilt - Rig.Walk.Pitch) * k);
        }

        // who fishes in what one looks at just now: from the boat or on the shore
        Angling Casts => yard is Cruiseview ? View.Cruise : yard is Castview ? View.Shorecast : yard is Freeview && View.Freesail.Angled1 ? View.Boatcast : (Angling)null;

        // while the boat sails or lies still: «Порыбачить», and what has been caught so far; true: pressed
        bool CastKeys(Cruise c, float u, float left, float right, float bottom, float w, float s)
        {
            if (!c.Crewed) return false; if (Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "angle", "Порыбачить")) { creelOpen = false; if (c.Angle()) { SoundView.Now?.Sounds.Tap(); yardNext = 0; } else Toast("Здесь слишком мелко. Отплывём подальше", false, 3); return true; }
            if (c.Log.Met > 0 && CreelKey(u, right, bottom, w, s)) return true; if (!creelOpen) return false; DrawCreel(c.Log, u, left, right - w - 24 * u - s, bottom); return true;
        }
        bool CreelKey(float u, float right, float bottom, float w, float s) { if (!Key(new Rect(right - w - 8 * u - s, bottom - 2 * s - 8 * u, s, s), "fish", "", creelOpen, true, false, "Улов")) return false; creelOpen = !creelOpen; SoundView.Now?.Sounds.Tap(); return true; }
        void AngleKeys(Angling c, float u, float left, float right, float bottom, float w, float s, bool lays)
        {
            var b = c.Fishing; bool waits = b == Angling.Bout.Wait || b == Angling.Bout.Bite, more = b == Angling.Bout.Show || b == Angling.Bout.Rest || b == Angling.Bout.Miss; var main = new Rect(right - w, bottom - s, w, s);
            if (waits) { if (Key(main, "angle", "Подсекай!", b == Angling.Bout.Bite)) { c.Strike(); return; } } else if (Key(main, "angle", more ? "Закинуть ещё" : b == Angling.Bout.Pull ? "Тянем!" : b == Angling.Bout.Toss ? "Отпускаем" : "Закидываем", false, more)) { creelOpen = false; c.Again(); SoundView.Now?.Sounds.Tap(); return; }
            bool boat = !(c is Shorecast); if (boat && Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "next", "Плыть дальше", false, b != Angling.Bout.Toss && b != Angling.Bout.Pull)) { creelOpen = false; if (c is Boatcast own) own.Away(); else View.Cruise.Away(); yardNext = 0; SoundView.Now?.Sounds.Tap(); return; }
            if (Key(new Rect(right - w - 8 * u - s, bottom - s, s, s), "shutter", "", false, true, false, "Снимок")) { OpenSnap(); return; } if (boat ? CreelKey(u, right, bottom, w, s) : Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), "fish", "Улов", creelOpen)) { if (!boat) { creelOpen = !creelOpen; SoundView.Now?.Sounds.Tap(); } return; }
            if (creelOpen) DrawCreel(c.Log, u, left, right - w - 24 * u - s, bottom); else YardWords(u, left, right - w - 24 * u - s, bottom, lays, yard.Name(0), 0);
        }

        // all kinds in two rows; a touch elsewhere leaves it open, the button or the next bite closes it
        void DrawCreel(Catch log, float u, float left, float right, float bottom)
        {
            const int EACH = 8, ROWS = 3; creel ??= new Creel(); CardStyles(u); JournalStyles(u); Aim(u); float pad = 9 * u, head = 24 * u, bw = Mathf.Min(right - left, 690 * u), cell = (bw - 2 * pad) / EACH, pic = Mathf.Min(cell - 6 * u, 76 * u), ph = pic * Creel.HIGH, name = 17 * u, high = ph + 2 * name + 5 * u, bh = 2 * pad + head + ROWS * high;
            var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 3 * u, bw - 2 * pad, head), log.Met == Catch.Of ? "Улов: все " + Catch.Of + " рыб!" : "Улов: " + log.Met + " из " + Catch.Of, aimName);
            for (int n = 0; n < Catch.KINDS.Length; n++)
            {
                int k = n < Catch.BOOT ? n : n == Catch.KINDS.Length - 1 ? Catch.BOOT : n + 1; bool met = log.Times[k] > 0; var at = new Rect(bar.x + pad + n % EACH * cell, bar.y + pad + head + n / EACH * high, cell, high); if (creel.Of(k, met) is Texture t) GUI.DrawTextureWithTexCoords(new Rect(at.x + (cell - pic) * .5f, at.y, pic, ph), t, new Rect(0, (1 - Creel.HIGH) * .5f, 1, Creel.HIGH));
                var was = bcardLine.alignment; bcardLine.alignment = TextAnchor.MiddleCenter; bool wrap = bcardLine.wordWrap; bcardLine.wordWrap = false; string word = met ? Catch.KINDS[k].Name : "?"; string[] from = !met && Catch.KINDS[k].Land > 0 ? Voyage.LANDS[Catch.KINDS[k].Land].Name.Split(' ') : null; if (from != null) word = from[0]; int size = Lettering.Fit(bcardLine, word, cell - 4 * u, .6f); GUI.Label(new Rect(at.x, at.y + ph, cell, name), word, bcardLine); bcardLine.fontSize = size; if (met && k != Catch.BOOT) GUI.Label(new Rect(at.x, at.y + ph + name - 2 * u, cell, name), log.Best[k] + " см", bcardLine); if (from != null && from.Length > 1) { size = Lettering.Fit(bcardLine, from[1], cell - 4 * u, .6f); GUI.Label(new Rect(at.x, at.y + ph + name - 2 * u, cell, name), from[1], bcardLine); bcardLine.fontSize = size; } bcardLine.alignment = was; bcardLine.wordWrap = wrap;
            }
        }
    }

    // the pictures of the fish: those met in their colours, the others as dark shapes
    public sealed class Creel
    {
        public const float HIGH = .68f; readonly Pictures pictures; Material plain, dark; Mesh last;
        public Creel() { pictures = new Pictures(key => { if (plain == null) plain = Pictures.Paint(null, false); if (dark == null && plain != null) { dark = new Material(plain); dark.SetFloat("_Shade", .16f); } if (last != null) Object.Destroy(last); string type = "own_fsh_" + key.Substring(1); last = HeadlandArt.Shape(type, QualitySettings.activeColorSpace == ColorSpace.Gamma, (p, n, c, t) => Herds.Shape(type, p, n, c, t)); return (last, key[0] == '+' ? plain : dark); }, -78, 7, 192, false); }
        public Texture Of(int k, bool met) => pictures.Get((met ? "+" : "-") + k);
        public void Update() { pictures.Update(); if (last != null) { Object.Destroy(last); last = null; } }
        public void Destroy() { pictures.Destroy(); if (last != null) Object.Destroy(last); if (plain != null) Object.Destroy(plain); if (dark != null) Object.Destroy(dark); }
    }
}
