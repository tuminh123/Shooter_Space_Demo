using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BulletDamage : DamageBase<BulletCtrl>
{
    public event System.Action OnBulletHit;

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
    }
    public override void SetDamage()
    {
        OnBulletHit?.Invoke();
    }

    protected override void ResetValue()
    {
        base.ResetValue();
        damageAmount = parent.GetBulletData().damage;
    }
}
