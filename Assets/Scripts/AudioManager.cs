using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSourceMenu;
    [SerializeField] AudioSource audioSourceFx;
    public Sound[] sounds;

    private static AudioManager instance = null;
    public static AudioManager Instance { get { return instance; } }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        // Загружаем сохранённую громкость (2 настройки)
        if (audioSourceMenu != null)
            audioSourceMenu.volume = PlayerPrefs.GetFloat("MenuVolume", 0.5f);
        if (audioSourceFx != null)
            audioSourceFx.volume = PlayerPrefs.GetFloat("SfxVolume", 0.7f);
    }

    public void PlaySound(SoundType soundType)
    {
        Sound sound = Array.Find(sounds, item => item.soundType == soundType);
        if (sound == null || sound.audioClip == null) return;

        if (soundType == SoundType.Button)
        {
            if (audioSourceMenu != null)
                audioSourceMenu.PlayOneShot(sound.audioClip);
        }
        else
        {
            if (audioSourceFx != null)
                audioSourceFx.PlayOneShot(sound.audioClip);
        }
    }

    public float GetSfxVolume()
    {
        return audioSourceFx != null ? audioSourceFx.volume : 0.7f;
    }

    public void SetSfxVolume(float _volume)
    {
        if (audioSourceFx != null)
            audioSourceFx.volume = _volume;
        PlayerPrefs.SetFloat("SfxVolume", _volume);
        PlayerPrefs.Save();
    }

    public float GetMenuVolume()
    {
        return audioSourceMenu != null ? audioSourceMenu.volume : 0.5f;
    }

    public void SetMenuVolume(float _volume)
    {
        if (audioSourceMenu != null)
            audioSourceMenu.volume = _volume;
        PlayerPrefs.SetFloat("MenuVolume", _volume);
        PlayerPrefs.Save();
    }
}

public enum SoundType
{
    Button, Food, GameOver, PowerUp
}

[Serializable]
public class Sound
{
    public SoundType soundType;
    public AudioClip audioClip;
}