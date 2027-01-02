// Step U1205 «Открытие земли»: a new land is the greatest thing an expedition brings, and it was shown from high above with three lines of words over it. Now a veil of cloud takes the player to the ship that lies
// off that shore: from behind the helmsman one sees the clouds part, the hills and the trees come out, and the name of the land stands over them. Then the camera rises to where the whole land is seen, and only
// there a page tells what it has in store (Runtime/NewfoundPanel). A touch goes on at once. It is not shown over an open sheet, in the middle of the player's work or with reduced motion: then it is as before (Core/Voyage.FlyTo).
// After the game has been closed «Показать» in «С возвращением!» shows the same.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float INTO = .5f, OUTOF = 1.5f, PARTS = .7f, CALLED = 1.5f, SHOWN = 8.6f, OVERLOOK = 38;      // s: the veil closes, opens; so long after that the clouds begin to part, the name comes, the camera leaves; from how far the land is seen then
        int shoreK, shoreAt; float shoreFrom; Company shoreSeat; double shoreX, shoreZ, shoreRot; float shoreYaw;      // the land that is shown, 0: none; shoreAt: 0 the veil closes, 1 beside the ship, 2 up over the land

        // something is being shown and the messages wait
        bool Shown => landing > 0 || shoreK > 0 || feastOn || seekOn;

        bool ShowShore(int k, bool rehearsed = false)
        {
            if (shoreK > 0) return true; if (yard is Aboardview && !rehearsed) { EndYard(); selB = null; } if (!Greets && !rehearsed || View.Land.ArtRevision < 455 || k < 1 || k >= Voyage.LANDS.Length || View.Landfall == null || View.Landfall.Reduced || Shown || Rig.Walk != null || View.Photo || Reading || welcomeOpen || helloOpen || stageOpen || remindOpen || earthMode || clearMode || buildMode || Works.Op != null || Placing) return false;
            if (!View.Voyage.Offing(k, out shoreX, out shoreZ, out shoreRot)) return false; shoreK = k; shoreAt = 0; shoreFrom = Time.unscaledTime; shoreYaw = Rig.yaw; HushStroll(); View.Voyage.Lies = true; if (CloudView.Now != null) CloudView.Now.Hold(k, shoreX, shoreZ, System.Math.Atan2(Voyage.LANDS[k].Cx - shoreX, Voyage.LANDS[k].Cz - shoreZ)); return true;
        }

        void ShoreTurn()
        {
            if (shoreK == 0) return; float now = Time.unscaledTime - shoreFrom;
            if (shoreAt == 0)
            {
                if (now < INTO) return; shoreAt = 1; View.Voyage.Anchor(shoreK, shoreX, shoreZ, shoreRot); Glide(0); var L = Voyage.LANDS[shoreK]; double turn = System.Math.Atan2(shoreX - L.Cx, shoreZ - L.Cz); shoreSeat = new Company { Tower = true, Perched = true, Aside = .42 };
                Rig.WalkWith(p => { shoreSeat.Set(shoreX, LandShape.WATER + .85, shoreZ, 2.4, LandShape.WATER - 1, turn, 0, Time.deltaTime); p[0] = shoreSeat.X; p[1] = shoreSeat.Y; p[2] = shoreSeat.Z; p[3] = turn; }, View.Open, shoreSeat); Rig.Sudden(); return;
            }
            Glide(now - INTO); if (shoreAt == 1) { if (now > INTO + PARTS) CloudView.Now?.Hold(0); if (now - Time.unscaledDeltaTime < INTO + CALLED && now >= INTO + CALLED) SoundView.Now?.Sounds.Fanfare(); if (now > INTO + SHOWN || Rig.Walk == null) Overlook(); return; }
            if (Rig.WalkK <= 0) EndShore();
        }
        // the ship still comes a little nearer, slower and slower
        void Glide(float since) { double left = Voyage.GLIDES * System.Math.Exp(-System.Math.Max(0, since) * .42); if (left < .02) left = 0; View.Voyage.Sails(Voyage.OFF + left, out double x, out double z, out double rot); ShipView.Stage = new Vector3((float)x, (float)rot, (float)z); }
        void Overlook()
        {
            var L = Voyage.LANDS[shoreK]; CloudView.Now?.Hold(0); shoreAt = 2; var to = new Vector4((float)L.Cx, (float)L.Cz, OVERLOOK, shoreYaw); if (Rig.Walk != null) Rig.WalkEnd(to);
        }
        void EndShore(bool tells = true) { if (shoreK == 0) return; if (shoreAt < 2) Overlook(); int k = shoreK; shoreK = 0; shoreSeat = null; ShipView.Stage = null; View.Voyage.Lies = false; if (tells) OpenFound(k); }
        void SkipShore() { if (shoreAt == 1) Overlook(); }

        void DrawShore(float u, float left, float right, float top, float bottom)
        {
            if (Event.current.type != EventType.Repaint) return; float now = Time.unscaledTime - shoreFrom, seen = now - INTO; var was = GUI.color; ShownStyles(u);
            float veil = now < INTO ? now / INTO : Mathf.Clamp01(1 - seen / OUTOF); if (veil > 0) Veil(veil);
            float name = shoreAt == 2 ? 0 : Mathf.Clamp01((seen - CALLED) / .8f) * Mathf.Clamp01((SHOWN - seen) / .7f); if (name > 0) Named(Voyage.LANDS[shoreK].Name, "Новая земля открыта", left, right, top + (bottom - top) * .03f, name, u);
            if (shoreAt == 1) Skippable(left, right, bottom, Mathf.Clamp01((seen - CALLED - 1.5f) / .6f), u); GUI.color = was;
        }
    }
}
