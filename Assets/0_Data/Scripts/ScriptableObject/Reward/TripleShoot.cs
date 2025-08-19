using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Triple Shoot", menuName = "Reward Data/Triple Shoot")]
public class TripleShoot : RewardData
{
    public override void ApplyReward(ShipCtrl shipCtrl)
    {
        base.ApplyReward(shipCtrl);
        shipCtrl.ShipShooting.SetCountBullet(3);
    }
}
