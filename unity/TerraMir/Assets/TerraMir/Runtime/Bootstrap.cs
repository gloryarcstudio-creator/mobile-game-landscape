// Builds the stage 2 scene in code, so the project needs no hand-made scene: ground and sea, the camera rig,
// sun and sky light, trees, bushes, boulders and buildings, the clouds over closed lands, and the land tools. Runs once when any scene starts playing.
using UnityEngine;

namespace TerraMir
{
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Object.FindFirstObjectByType<LandView>() != null) return;
            Application.targetFrameRate = 60;

            var sky = new Color(.827f, .914f, .925f);                 // 0xd3e9ec, the prototype's sky
            var view = new GameObject("TerraMir").AddComponent<LandView>();
            if (!view.enabled) return;

            var camGo = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.GetComponent<Camera>();
            if (cam == null) cam = camGo.AddComponent<Camera>();   // not ??: Unity's missing components are not C# null
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = sky;
            var rig = camGo.GetComponent<CameraRig>();
            if (rig == null) rig = camGo.AddComponent<CameraRig>();
            rig.View = view;
            var w = view.World;
            if (w.camDist > 0) { rig.tx = w.camX; rig.tz = w.camZ; rig.yaw = w.camYaw; rig.pitch = w.camPitch; rig.dist = w.camDist; }
            rig.Apply();

            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) Object.Destroy(l.gameObject);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, .945f, .816f);                  // 0xfff1d0
            sun.intensity = .75f;                                      // three.js 2.3 / pi
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.LookRotation(new Vector3(16, -30, 12));
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.67f, .67f, .67f);
            RenderSettings.ambientEquatorColor = new Color(.6f, .63f, .6f);
            RenderSettings.ambientGroundColor = new Color(.42f, .47f, .40f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = sky; RenderSettings.fogStartDistance = 55; RenderSettings.fogEndDistance = 130;
            QualitySettings.shadowDistance = 90;

            var flora = view.gameObject.AddComponent<FloraView>();
            flora.View = view;
            var houses = view.gameObject.AddComponent<BuildingView>();
            houses.View = view;

            var clouds = view.gameObject.AddComponent<CloudView>();
            clouds.View = view; clouds.Cam = cam;

            var tool = view.gameObject.AddComponent<EarthTool>();
            tool.View = view; tool.Rig = rig;
        }
    }
}
