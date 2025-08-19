using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPrefabData : PrefabData<EnemyCtrl>
{
    public override string GetFileName()
    {
        return Const.ENEMY;
    }
}
