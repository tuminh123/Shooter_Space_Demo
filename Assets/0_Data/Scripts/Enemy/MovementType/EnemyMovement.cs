using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyMovement : ObjectMovement<EnemyCtrl>
{
    protected override void ResetValue()
    {
        base.ResetValue();
        speed = parent.GetEnemyData().speed;
    }
}
