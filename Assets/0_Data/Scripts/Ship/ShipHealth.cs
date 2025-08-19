using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipHealth : HealthBase<ShipCtrl>
{
    protected override void Start()
    {
        base.Start();
        parent.ShipStat.GetLevelSystem().OnLevelUp += ResetHealth;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        parent.ShipStat.GetLevelSystem().OnLevelUp -= ResetHealth;
    }

    public override Faction GetFaction()
    {
        return Faction.Ally;
    }

    public override void OnDead()
    {
        GameOver_UI.Instance.Show();
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        maxHealth = parent.GetShipMaxHealth(); 
    }
}
