using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BulletMovement : ObjectMovement<BulletCtrl>
{
    protected override void ResetValue()
    {
        base.ResetValue();
        speed = parent.GetBulletData().speed;
    }
}
