using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDeSpawn : DeSpawnByTime<BulletCtrl>
{
    protected override void Start()
    {
        base.Start();
        parent.GetBulletDamage().OnBulletHit += OnBulletHit;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        parent.GetBulletDamage().OnBulletHit -= OnBulletHit;
    }
    public void OnBulletHit()
    {
        FxSpawn.Instance.Spawn(Const.HitFX, parent.transform.position, Quaternion.identity);
        SoundManager.Instance.PlayerSound(SoundType.hit);
        DoDeSpawn();
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        durationTime = 5f;
    }
}
