using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Summon ShipOne", menuName = "Reward Data/Summon ShipOne")]
public class ShipOneSummon : RewardData
{
    public override void ApplyReward(ShipCtrl shipCtrl)
    {
        base.ApplyReward(shipCtrl);
        ShipOne shipOne = SummonRewardSpawn.Instance.Spawn(Const.SHIPONE,shipCtrl.transform.position, Quaternion.identity) as ShipOne;
    }
}
