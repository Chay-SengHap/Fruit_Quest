using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [Header("Audio")]
    // Drag your AudioMixer asset here in the Inspector
    public AudioMixer audioMixer;

    // Drag your volume Slider here in the Inspector
    public Slider volumeSlider;

    [Header("Mute Icon (Optional)")]
    // Drag the RawImage on your volume icon button here
    public RawImage iconImage;
    // Texture shown when sound is ON (e.g., Btn_Icon_Audio_Green)
    public Texture soundOnIcon;
    // Texture shown when sound is MUTED (e.g., muted_icon)
    public Texture soundOffIcon;

    // Must match the exposed parameter name in AudioMixer
    private string parameterName = "MasterVolumn";

    private bool isMuted = false;
    private float volumeBeforeMute = 1f;

    void Start()
    {
        // Load the saved volume (default is 1 = full volume)
        float savedVolume = PlayerPrefs.GetFloat(parameterName, 1f);

        // Set the slider handle to match the saved volume
        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
        }

        // Apply the saved volume to the AudioMixer
        SetVolume(savedVolume);
    }

    // Connect this function to the Slider's "On Value Changed" event (Dynamic float)
    public void SetVolume(float sliderValue)
    {
        // Keep the value above 0 so Mathf.Log10 doesn't break
        float safeValue = Mathf.Clamp(sliderValue, 0.0001f, 1f);

        // Convert slider value (0..1) into decibels (-80..0) for Unity's AudioMixer
        float volumeInDecibels = Mathf.Log10(safeValue) * 20f;
        audioMixer.SetFloat(parameterName, volumeInDecibels);

        // Save the volume so it stays the same next time the game opens
        PlayerPrefs.SetFloat(parameterName, safeValue);

        // Update mute state and icon based on slider value
        isMuted = safeValue <= 0.0001f;
        UpdateIcon();
    }

    // Connect this function to the volume icon Button's "On Click ()" event
    public void ToggleMute()
    {
        if (isMuted)
        {
            // Unmute: restore the previous volume (default to full if it was 0)
            float restoreValue = volumeBeforeMute > 0.0001f ? volumeBeforeMute : 1f;
            isMuted = false;

            if (volumeSlider != null)
            {
                volumeSlider.value = restoreValue;
            }
            else
            {
                SetVolume(restoreValue);
            }
        }
        else
        {
            // Mute: remember the current volume, then turn it down to silent
            float currentVolume = volumeSlider != null
                ? volumeSlider.value
                : PlayerPrefs.GetFloat(parameterName, 1f);

            if (currentVolume > 0.0001f)
            {
                volumeBeforeMute = currentVolume;
            }

            isMuted = true;

            if (volumeSlider != null)
            {
                volumeSlider.value = 0.0001f;
            }
            else
            {
                SetVolume(0.0001f);
            }
        }

        UpdateIcon();
    }

    private void UpdateIcon()
    {
        if (iconImage == null) return;

        if (isMuted && soundOffIcon != null)
        {
            iconImage.texture = soundOffIcon;
        }
        else if (!isMuted && soundOnIcon != null)
        {
            iconImage.texture = soundOnIcon;
        }
    }
}
