using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseMovement : EnemyMovement
{
    public override Vector3 GetDirMove()
    {
        return Vector3.down;
    }
}
