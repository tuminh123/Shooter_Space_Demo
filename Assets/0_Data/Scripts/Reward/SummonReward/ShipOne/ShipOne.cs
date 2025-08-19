using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipOne : SummonRewardCtrl
{
    [SerializeField] private ShipOneHealth health;
    //get
    public ShipOneHealth Health => health;

    public override string GetObjectName()
    {
        return Const.SHIPONE;
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadHealth();
    }

    private void LoadHealth()
    {
        if (health != null) return;
        health = GetComponentInChildren<ShipOneHealth>();
    }
}
