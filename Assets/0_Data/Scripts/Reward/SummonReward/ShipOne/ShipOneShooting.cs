using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipOneShooting : ObjectShoot<ShipOne>
{
    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(Shooting), 0, 3f);
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        CancelInvoke();
    }
    public override void BulletInstance()
    {
        BulletSpawn.Instance.Spawn(Const.PLASMBULLET,transform.position,Quaternion.identity);
    }

    public override void Shooting()
    {
        BulletInstance();
    }
}
