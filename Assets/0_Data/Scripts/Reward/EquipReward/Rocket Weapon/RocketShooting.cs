using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketShooting : ObjectShoot<RocketWeapon>
{
    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(Shooting), 0, 5);
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        CancelInvoke();
    }
    public override void BulletInstance()
    {
        int count = 3;
        for (int i = 0; i < count; i++)
        {
            float spacing = 6;

            RocketBullet rocketBullet = BulletSpawn.Instance.Spawn(Const.ROCKETBULLET, transform.position, Quaternion.identity) as RocketBullet;
            if (rocketBullet == null) return;

            float offset = (i - (count - 1) / 2f) * spacing;
            rocketBullet.transform.position += new Vector3(offset, 0, 0);
        }
        
    }

    public override void Shooting()
    {
        BulletInstance();
    }
}
