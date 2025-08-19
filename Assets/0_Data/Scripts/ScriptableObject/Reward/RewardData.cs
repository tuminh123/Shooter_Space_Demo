using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum RewardType
{
    None = 0,
    Summon = 1,
    Equipment = 2 ,
    Skill = 3,
    UpgradeStat = 4,
}
public abstract class RewardData : ScriptableObject
{
    public RewardType rewardType;
    public Sprite icon;

    [TextArea(10, 100)]
    public string description;

    public virtual void ApplyReward(ShipCtrl shipCtrl)
    {
        if (shipCtrl == null) return;
    }
}
