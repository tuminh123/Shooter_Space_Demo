using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipOneDeSpawn : DeSpawn<ShipOne>
{
    protected override void Start()
    {
        base.Start();
        parent.Health.OnDeadEvent += ShipDestroy;
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        parent.Health.OnDeadEvent -= ShipDestroy;
    }
    public void ShipDestroy()
    {
        DoDeSpawn();
        spawn.SetParent(parent, spawn.Holder);
    }
}
