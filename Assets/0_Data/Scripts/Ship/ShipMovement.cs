using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovement : ObjectMovement<ShipCtrl>
{
    protected override void ResetValue()
    {
        base.ResetValue();
        speed = parent.GetShipSpeed();
    }
    public override Vector3 GetDirMove()
    {
        float x, y;
        x = InputManager.Instance.XInput;
        y = InputManager.Instance.YInput;
        return new Vector3(x, y, 0);
    }
}
