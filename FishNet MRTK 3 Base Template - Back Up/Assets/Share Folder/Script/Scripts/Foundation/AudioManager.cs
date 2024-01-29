using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private AudioSource voiceAudiosource;
    [SerializeField] private AudioSource effectsAudiosource;   //Sound effects

    public enum AudioType
    {
        Voice,
        SoundEffect
    }

    private void Start()
    {
        if (voiceAudiosource == null)
            Debug.LogWarning("Warning: Audio Manager's Voice Audio Source missing!");

        if (effectsAudiosource == null)
            Debug.LogWarning("Warning: Audio Manager's Effects Audio Source missing!");
    }

    public void PlayOneshot(AudioType _audiotype, AudioClip _audioclip)
    {
        switch (_audiotype)
        {
            case AudioType.Voice:
                voiceAudiosource.PlayOneShot(_audioclip);
                break;

            case AudioType.SoundEffect:
                effectsAudiosource.PlayOneShot(_audioclip);
                break;
        }
    }

    public void StopPlayingAudio(AudioType _audiotype)
    {
        switch (_audiotype)
        {
            case AudioType.Voice:
                voiceAudiosource.Stop();
                break;

            case AudioType.SoundEffect:
                effectsAudiosource.Stop();
                break;
        }
    }

    public void StopPlayingAudio()
    {
        voiceAudiosource.Stop();
        effectsAudiosource.Stop();
    }
}
