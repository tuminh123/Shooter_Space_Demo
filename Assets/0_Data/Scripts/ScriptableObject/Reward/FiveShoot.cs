using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Five Shoot", menuName = "Reward Data/Five Shoot")]
public class FiveShoot : RewardData
{
    public override void ApplyReward(ShipCtrl shipCtrl)
    {
        base.ApplyReward(shipCtrl);
        shipCtrl.ShipShooting.SetCountBullet(5);
    }
}
