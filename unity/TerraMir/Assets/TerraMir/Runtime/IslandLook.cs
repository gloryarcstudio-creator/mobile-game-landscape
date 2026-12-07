using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace TerraMir
{
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class IslandLook : MonoBehaviour
    {
        const string Preference = "TerraMir.IslandLook.Enabled";
        PostProcessLayer cameraLayer;
        PostProcessProfile profile;
        AmbientOcclusion contactShadows;

        public bool Available => cameraLayer != null;
        public bool IsEnhanced => Available && cameraLayer.enabled;

        void Awake()
        {
            var resources = Resources.Load<PostProcessResources>("TerraMir/IslandPostProcessResources");
            if (resources == null)
            {
                Debug.LogError("Terra Mir: не удалось загрузить ресурсы Unity Post Processing.", this);
                return;
            }

            profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            profile.name = "Синий пролив";
            var grade = profile.AddSettings<ColorGrading>();
            grade.enabled.Override(true);
            grade.gradingMode.Override(GradingMode.LowDefinitionRange);
            grade.saturation.Override(8f);
            grade.contrast.Override(3f);
            grade.brightness.Override(0f);
            grade.lift.Override(new Vector4(1f,1f,1f,0f));
            grade.gain.Override(new Vector4(1f,1f,1f,0f));

            contactShadows = profile.AddSettings<AmbientOcclusion>();
            contactShadows.mode.Override(AmbientOcclusionMode.MultiScaleVolumetricObscurance);
            contactShadows.ambientOnly.Override(false);
            contactShadows.intensity.Override(.55f);
            contactShadows.thicknessModifier.Override(.65f);
            ApplyQuality(IslandQuality.High);

            // Use the camera's layer only for selecting effect volumes. No renderers or colliders are added.
            var volume = gameObject.AddComponent<PostProcessVolume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
            cameraLayer = gameObject.AddComponent<PostProcessLayer>();
            cameraLayer.Init(resources);
            cameraLayer.volumeLayer = 1 << gameObject.layer;
            cameraLayer.volumeTrigger = transform;
            cameraLayer.fog.enabled = false;  // The island and its weather already render their own fog.
            cameraLayer.antialiasingMode = PostProcessLayer.Antialiasing.None; // IslandQuality manages MSAA.
            cameraLayer.enabled = PlayerPrefs.GetInt(Preference, 1) != 0;
            IslandQuality.Changed += ApplyQuality;
        }

        void ApplyQuality(bool high)
        {
            contactShadows.enabled.Override(high && !Application.isMobilePlatform && SystemInfo.supportsComputeShaders);
        }

        public void Toggle()
        {
            if (!Available) return;
            cameraLayer.enabled = !cameraLayer.enabled;
            PlayerPrefs.SetInt(Preference, cameraLayer.enabled ? 1 : 0);
            PlayerPrefs.Save();
        }

        void OnDestroy()
        {
            IslandQuality.Changed -= ApplyQuality;
            if (profile == null) return;
            foreach (var effect in profile.settings) Destroy(effect);
            Destroy(profile);
        }
    }
}
