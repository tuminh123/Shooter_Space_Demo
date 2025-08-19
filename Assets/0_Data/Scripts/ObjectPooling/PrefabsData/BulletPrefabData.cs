using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPrefabData : PrefabData<BulletCtrl>
{
    public override string GetFileName()
    {
        return Const.BULLET;
    }
}   
