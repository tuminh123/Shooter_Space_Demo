using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletDamage : BulletDamage
{
    public override Faction GetFaction()
    {
        return Faction.Enemy;
    }
}
