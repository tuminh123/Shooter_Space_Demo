using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManger : MusicController<MusicManger>
{
    protected override void Awake()
    {
        base.Awake();
        audioSource.volume = volume;
    }
    public override void UpVolume()
    {
        base.UpVolume();
        audioSource.volume = volume;
    }
    public override void DownVolume()
    {
        base.DownVolume();
        audioSource.volume = volume;
    }
}
