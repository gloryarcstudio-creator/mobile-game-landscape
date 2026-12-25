// Step U736: measures how fast the pictures come and hands it to Core/Smoothness, which makes the game cheaper on a phone that cannot keep up.
using UnityEngine;

namespace TerraMir
{
    public sealed class PaceView : MonoBehaviour
    {
        public static bool Works = true;                                        // the headless stand has no pace of its own
        static float shown, slow; float sum; int n;
        public static int PerSecond => shown > 0 ? Mathf.RoundToInt(1 / shown) : 0;       // for the menu
        public static int Slowest => slow > 0 ? Mathf.RoundToInt(1 / slow) : 0;            // of two seconds, since the start

        bool under;                                                 // the first frame has come: what the views were made of is let go (step U863)
        void Update()
        {
            if (!under) { under = true; Models.Forget(); Forge.End(); }
            float dt = Time.unscaledDeltaTime; if (dt < .25f) { sum += dt; n++; } if (sum > 2) { shown = sum / n; if (Time.unscaledTime > 20 && shown > slow) slow = shown; sum = 0; n = 0; }
            if (Works && IslandQuality.Auto && Application.isMobilePlatform && IslandQuality.Keeper.Frame(dt)) IslandQuality.Keep();
        }
        void OnApplicationPause(bool paused) { if (!paused) IslandQuality.Keeper.Rest(); }
    }
}
