using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SummonRewardCtrl : ObjectParent<SummonRewardCtrl>, IObjectPool
{
    [SerializeField] protected SummonRewardObjData summonObjData;
    //get
    public SummonRewardObjData SummonObjData => summonObjData;

    public abstract string GetObjectName();

    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadSummonObjData();
    }

    private void LoadSummonObjData()
    {
        if (summonObjData != null) return;
        string path = $"{Const.SUMMONREWARD}/{GetObjectName()}";
        summonObjData = Resources.Load<SummonRewardObjData>(path);
    }
}
