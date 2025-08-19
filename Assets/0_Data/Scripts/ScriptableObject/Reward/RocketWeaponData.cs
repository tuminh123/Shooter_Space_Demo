using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Rocket Weapon", menuName = "Reward Data/Rocket Weapon")]
public class RocketWeaponData : RewardData
{
    public Transform rocketWeaponPrefabs;
    public override void ApplyReward(ShipCtrl shipCtrl)
    {
        base.ApplyReward(shipCtrl);
        if (rocketWeaponPrefabs == null) return;

        Vector3 pos = shipCtrl.transform.position + new Vector3(-10,0,0);
        Transform laze = Instantiate(rocketWeaponPrefabs,pos,Quaternion.identity);
        laze.SetParent(shipCtrl.transform);

    }
}
