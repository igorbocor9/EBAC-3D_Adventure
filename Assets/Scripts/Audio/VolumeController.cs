
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    public AudioMixer audioMixer;

    public void SetMusicVolume(float volume)
    {
        SetVolume("Music", volume);
    }

    public void SetSFXVolume(float volume)
    {
        SetVolume("SFX", volume);
    }

    private void SetVolume(string parameter, float volume)
    {
        float volumeDB = volume > 0.0001f
            ? Mathf.Log10(volume) * 20f
            : -80f;

        bool success = audioMixer.SetFloat(parameter, volumeDB);
    }
}
