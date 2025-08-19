using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonRewardPrefabsData : PrefabData<SummonRewardCtrl>
{
    public override string GetFileName()
    {
        return Const.SUMMONREWARD;
    }
}
