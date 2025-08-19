using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade TenPercen Health", menuName = "Reward Data/Upgrade TenPercen Health")]
public class UpgradeTenPercenHealth : RewardData
{
    public override void ApplyReward(ShipCtrl shipCtrl)
    {
        base.ApplyReward(shipCtrl);
        float currentMaxHealth = shipCtrl.ShipHealth.MaxHealth;
        float healthBonus = currentMaxHealth * 0.1f;
        float healthReward = currentMaxHealth + healthBonus;
        shipCtrl.ShipHealth.SetMaxHealth(Mathf.RoundToInt(healthReward));
        shipCtrl.ShipHealth.ResetHealth();
    }
}
