using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : HealthBase<EnemyCtrl>
{
    public override Faction GetFaction()
    {
        return Faction.Enemy;
    }

    public override void OnDead()
    {
        Debug.Log("Enemy is dead");
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        maxHealth = parent.GetEnemyData().maxHealth;
    }
}
