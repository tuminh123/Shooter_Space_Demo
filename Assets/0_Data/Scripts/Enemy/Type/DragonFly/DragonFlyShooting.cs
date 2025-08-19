using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragonFlyShooting : EnemyShooting
{
    public override void BulletInstance()
    {
        BulletSpawn.Instance.Spawn(Const.DRAGONFLYBULLET, transform.position, Quaternion.identity);
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        delayTime = 3f;
    }

}
