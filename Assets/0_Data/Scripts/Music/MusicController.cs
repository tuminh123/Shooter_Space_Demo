using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MusicController<T> : Singleton<T> where T : MonoClassBase
{
    public event System.Action OnSoundClick;

    protected AudioSource audioSource;
    protected float volume = 0.5f;

    protected override void Awake()
    {
        base.Awake();
        audioSource = GetComponent<AudioSource>();
    }

    public virtual void UpVolume()
    {
        volume += 0.1f;
        volume = Mathf.Clamp01(volume);
        OnSoundClick?.Invoke();
    }
    public virtual void DownVolume()
    {
        volume -= 0.1f;
        volume = Mathf.Clamp01(volume);
        OnSoundClick?.Invoke();
    }
    public float GetVolume()
    {
        return volume;
    }
}
