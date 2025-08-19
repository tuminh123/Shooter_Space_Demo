using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllyBulletDamage : BulletDamage
{
    public override Faction GetFaction()
    {
        return Faction.Ally;
    }
}
