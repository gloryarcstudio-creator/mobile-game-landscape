// Step U830: nothing springs onto the screen. A sheet, a card at the bottom, the bar of a mode and a message each come in over a fifth of a second: they grow out of
// nothing and slide the last bit of their way. What comes after what it was before (another resident's card, the next message) comes in anew. When a sheet is closed
// the shade behind it lifts as softly.
using System;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        enum Slot { Sheet, Card, Bar, Say }
        const float COMES = .2f, GOES = .25f, RISE = 26, LIFT = 18;   // how long something comes in, and how long a message fades, s; how far a sheet and a card slide, dp
        sealed class Entry { public object What; public float Key, From; public int Frame = -1; }
        readonly Entry[] entries = { new Entry(), new Entry(), new Entry(), new Entry() };
        float comes = 1, row = 1, rowFrom = -9;               // how much of what is being drawn is there already; of all the buttons over the land
        const float ROW = .5f; bool rowWaits;

        // the game begins without its buttons: they come in as the camera nears the ground, or as soon as the screen is touched. False: nothing of them yet
        bool Row()
        {
            if (View.Land.ArtRevision < 455) return true; if (Rig.Arriving > .36f && Input.touchCount == 0 && !Input.GetMouseButton(0)) { rowWaits = true; return false; }
            if (rowWaits) { rowWaits = false; rowFrom = Time.unscaledTime; } row = Mathf.Clamp01((Time.unscaledTime - rowFrom) / ROW); comes = row; if (row < 1) GUI.color = Pale(1); return true;
        }

        // what is drawn from here to Out() comes in from so far to the right and below; what, key: which one it is
        void In(Slot slot, object what, float key, float dx, float dy)
        {
            if (View.Land.ArtRevision < 455) return; var e = entries[(int)slot]; float now = Time.unscaledTime; if (e.Frame < Time.frameCount - 1 || !Equals(e.What, what) || e.Key != key) { e.What = what; e.Key = key; e.From = now; }
            e.Frame = Time.frameCount; float k = Mathf.Clamp01((now - e.From) / COMES); if (k >= 1) return; float left = (1 - k) * (1 - k) * (1 - k); comes = (1 - left) * row;
            GUI.color = Pale(1); GUI.matrix = Matrix4x4.Translate(new Vector3(Mathf.Round(dx * left), Mathf.Round(dy * left), 0));
        }
        void Out() { if (comes == 1) return; comes = row; GUI.color = Pale(1); GUI.matrix = Matrix4x4.identity; }

        // a message before it is gone
        void Fades(float rest) { if (rest >= GOES || View.Land.ArtRevision < 455) return; comes = Mathf.Min(comes, .999f) * Mathf.Clamp01(rest / GOES); GUI.color = Pale(1); }

        // a white that lets so much through; and the shade over the whole land behind a sheet, which does not slide with it
        Color Pale(float a) => new Color(1, 1, 1, a * comes);
        void Shade(Rect all, float r, float g, float b, float a)
        {
            var was = GUI.color; var at = GUI.matrix; GUI.matrix = Matrix4x4.identity; GUI.color = new Color(r, g, b, a * comes); GUI.DrawTexture(all, Texture2D.whiteTexture); GUI.color = was; GUI.matrix = at;
            shade = new Color(r, g, b, a * comes); shadeAt = Time.unscaledTime;
        }
        Color shade; float shadeAt = -9;
        void Lifts()
        {
            float k = (Time.unscaledTime - shadeAt) / COMES; if (k >= 1 || journalOpen || tradeOpen || shipOpen || decorOpen || View.Land.ArtRevision < 455) return;
            var was = GUI.color; GUI.color = new Color(shade.r, shade.g, shade.b, shade.a * (1 - k)); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = was;
        }
    }
}
