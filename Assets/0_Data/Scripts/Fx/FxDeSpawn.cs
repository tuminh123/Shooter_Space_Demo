using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FxDeSpawn : DeSpawnByTime<FxCtrl>
{
    protected override void ResetValue()
    {
        base.ResetValue();
        durationTime = 1f;
    }
}
