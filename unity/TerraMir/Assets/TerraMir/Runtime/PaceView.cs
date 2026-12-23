// Step U736: measures how fast the pictures come and hands it to Core/Smoothness, which makes the game cheaper on a phone that cannot keep up.
using UnityEngine;

namespace TerraMir
{
    public sealed class PaceView : MonoBehaviour
    {
        public static bool Works = true;                                        // the headless stand has no pace of its own
        static float shown; float sum; int n;
        public static int PerSecond => shown > 0 ? Mathf.RoundToInt(1 / shown) : 0;       // for the menu

        void Update()
        {
            float dt = Time.unscaledDeltaTime; if (dt < .25f) { sum += dt; n++; } if (sum > 2) { shown = sum / n; sum = 0; n = 0; }
            if (Works && IslandQuality.Auto && Application.isMobilePlatform && IslandQuality.Keeper.Frame(dt)) IslandQuality.Keep();
        }
        void OnApplicationPause(bool paused) { if (!paused) IslandQuality.Keeper.Rest(); }
    }
}
