using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    explosion,
    hit,
    shot_1,
    shot_2
}
public class SoundManager : MusicController<SoundManager>
{
    private Dictionary<SoundType, AudioClip> soundAudioClips;

    protected override void Awake()
    {
        base.Awake();
        soundAudioClips = new Dictionary<SoundType, AudioClip>();

        foreach (SoundType soundType in System.Enum.GetValues(typeof(SoundType)))
        {
            string path = $"{Const.MUSIC}/{Const.SOUNDFX}/{soundType.ToString()}";

            soundAudioClips[soundType] = Resources.Load<AudioClip>(path);
        }
    }
    public void PlayerSound(SoundType sound)
    {
        audioSource.PlayOneShot(soundAudioClips[sound], volume);
    }
    
}
