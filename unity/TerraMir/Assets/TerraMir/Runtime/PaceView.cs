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

        float swept;                                                // when Draws.Sweep was last asked
        int born;                                                   // the first frames: what the views were made of is let go (step U863), and the files it was read from, forty megabytes (step U864)
        void Update()
        {
            if (born < 2) { if (born++ == 0) { Models.Forget(); Forge.End(); } else Resources.UnloadUnusedAssets(); }
            if (Time.unscaledTime > swept + 60) { swept = Time.unscaledTime; Draws.Sweep(); }
            float dt = Time.unscaledDeltaTime; if (dt < .25f) { sum += dt; n++; } if (sum > 2) { shown = sum / n; if (Time.unscaledTime > 20 && shown > slow) slow = shown; sum = 0; n = 0; }
            if (Works && IslandQuality.Auto && Application.isMobilePlatform && IslandQuality.Keeper.Frame(dt)) IslandQuality.Keep();
        }
        void OnApplicationPause(bool paused) { Pictures.Lighten(); if (!paused) IslandQuality.Keeper.Rest(); }

        // step U864: the phone is short of memory: what can be made again is let go
        void OnEnable() => Application.lowMemory += Short;
        void OnDisable() => Application.lowMemory -= Short;
        static void Short() { Pictures.Lighten(); Draws.Sweep(); Resources.UnloadUnusedAssets(); System.GC.Collect(); }
    }
}
