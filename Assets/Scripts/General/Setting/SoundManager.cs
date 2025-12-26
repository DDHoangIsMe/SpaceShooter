using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip[] backgroundMusic;
    public AudioClip[] sfxClips;

    private Dictionary<string, float> sfxLastPlayedTime = new Dictionary<string, float>();
    public float sfxCooldown = 1; // thời gian tối thiểu giữa 2 lần phát cùng loại SFX

    void Start()
    {
        musicSource.loop = true;
        // SetVolume(GameManage.Instance.Volumn);
        // Instance.ChangeMusicSmoothly(ValueData.BG_NAMES[(int)BGNameEnum.Exploration_Loop]);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlaySFXByName(string nameParam)
    {
        if (sfxClips == null) return;
        AudioClip clip = System.Array.Find(sfxClips, c => c.name == nameParam);
        if (clip == null) return;

        float lastTime;
        sfxLastPlayedTime.TryGetValue(nameParam, out lastTime);

        if (Time.time - lastTime >= sfxCooldown)
        {
            PlaySFX(clip);
            sfxLastPlayedTime[nameParam] = Time.time;
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetVolumeBGM(float volume)
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }

    public void SetVolumeSFX(float volume)
    {
        sfxSource.volume = Mathf.Clamp01(volume);
    }

    public void ChangeMusicSmoothly(string nameSound, float fadeDuration = 1f)
    {
        if (backgroundMusic == null) return;

        AudioClip clip = System.Array.Find(backgroundMusic, c => c.name == nameSound);
        if (clip == null) return;
        
        ChangeMusicSmoothly(clip, fadeDuration);
    }

    public void ChangeMusicSmoothly(AudioClip newClip, float fadeDuration = 1f)
    {
        // "Change".LogInfo();
        StartCoroutine(FadeMusic(newClip, fadeDuration));
    }

    private IEnumerator FadeMusic(AudioClip newClip, float duration)
    {
        if (musicSource.isPlaying)
        {
            // Fade out
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                musicSource.volume = Mathf.Lerp(sfxSource.volume, 0f, t / duration);
                yield return null;
            }
            musicSource.Stop();
        }

        musicSource.clip = newClip;
        musicSource.Play();

        // Fade in
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(0f, sfxSource.volume, t / duration);
            yield return null;
        }

        musicSource.volume = sfxSource.volume;
    }
}