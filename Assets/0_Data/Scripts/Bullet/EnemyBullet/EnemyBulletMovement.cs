using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletMovement : BulletMovement
{
    public override Vector3 GetDirMove()
    {
        return Vector3.down;
    }
}
