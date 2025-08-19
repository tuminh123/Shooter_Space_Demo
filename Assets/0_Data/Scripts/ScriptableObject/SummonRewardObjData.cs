using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New SummonRewardObj", menuName = "Data/SummonRewardObj")]
public class SummonRewardObjData : ObjectData<SummonRewardCtrl>
{
    public float maxHp;
    public float speed;
}
