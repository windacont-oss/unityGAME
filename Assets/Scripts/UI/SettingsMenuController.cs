using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace RealLifeStory.UI
{
    public class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private AudioMixer masterMixer;
        [SerializeField] private Volume postProcessVolume;

        public void SetMasterVolume(float normalizedVolume)
        {
            float db = Mathf.Lerp(-80f, 0f, normalizedVolume);
            masterMixer.SetFloat("MasterVolume", db);
        }

        public void SetRayTracing(bool enabled)
        {
            if (postProcessVolume == null)
            {
                return;
            }

            if (postProcessVolume.profile.TryGet<ScreenSpaceReflection>(out var ssr))
            {
                ssr.active = enabled;
            }
        }

        public void SetShadowQuality(int qualityLevel)
        {
            QualitySettings.shadowResolution = qualityLevel switch
            {
                0 => UnityEngine.ShadowResolution.Medium,
                1 => UnityEngine.ShadowResolution.High,
                _ => UnityEngine.ShadowResolution.VeryHigh
            };
        }
    }
}
