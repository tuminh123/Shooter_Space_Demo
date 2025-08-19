using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FxPrefabsData : PrefabData<FxCtrl>
{
    public override string GetFileName()
    {
        return Const.FX;
    }
}
