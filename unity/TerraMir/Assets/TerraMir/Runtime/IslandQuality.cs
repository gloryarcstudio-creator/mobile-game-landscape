using UnityEngine;
namespace TerraMir
{
    public static class IslandQuality
    {
        const string Key="TerraMir.VisualQuality.U443";
        public static bool High => PlayerPrefs.GetInt(Key, Application.isMobilePlatform ? 0 : 1)==1;
        public static event System.Action<bool> Changed;
        public static string Label => High ? "Высокая" : "Экономная";
        public static void Toggle() { PlayerPrefs.SetInt(Key,High?0:1); PlayerPrefs.Save(); Apply(); }
        public static void Apply()
        {
            bool high=High;
            QualitySettings.antiAliasing=high?4:2;
            QualitySettings.anisotropicFiltering=AnisotropicFiltering.Enable;
            QualitySettings.shadowDistance=high?90:45;
            QualitySettings.shadowCascades=high?2:0;
            QualitySettings.shadowResolution=high?ShadowResolution.High:ShadowResolution.Medium;
            Changed?.Invoke(high);
        }
    }
}
