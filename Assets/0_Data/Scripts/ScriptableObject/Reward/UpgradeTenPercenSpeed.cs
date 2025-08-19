using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade TenPercen Speed", menuName = "Reward Data/Upgrade TenPercen Speed")]
public class UpgradeTenPercenSpeed : RewardData
{
    public override void ApplyReward(ShipCtrl shipCtrl)
    {
        base.ApplyReward(shipCtrl);
        float currentSpeed = shipCtrl.ShipMovement.GetSpeed();
        float speedBonus = currentSpeed * 0.1f;
        float speedReward = currentSpeed + speedBonus;
        shipCtrl.ShipMovement.SetSpeed(speedReward);
    }
}
