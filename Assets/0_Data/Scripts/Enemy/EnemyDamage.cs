using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : DamageBase<EnemyCtrl>
{
    public event System.Action OnDamage;
    public override Faction GetFaction()
    {
        return Faction.Enemy;
    }

    public override void SetDamage()
    {
        OnDamage?.Invoke();
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        damageAmount = parent.GetEnemyData().damage;
    }
}
