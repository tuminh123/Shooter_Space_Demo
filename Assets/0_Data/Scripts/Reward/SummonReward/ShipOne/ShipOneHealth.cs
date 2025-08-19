using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipOneHealth : HealthBase<ShipOne>
{
    public override Faction GetFaction()
    {
        return Faction.Ally;
    }

    public override void OnDead()
    {
        Debug.Log("Dead");
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        maxHealth = parent.SummonObjData.maxHp;
    }
}
