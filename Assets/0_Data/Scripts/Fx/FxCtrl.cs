using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class FxCtrl : MonoClassBase, IObjectPool
{
    [SerializeField] protected FxData fxData;
    public abstract string GetObjectName();

    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadFxData();
    }

    private void LoadFxData()
    {
        if (fxData != null) return;
        string path = $"{Const.FX}/{GetObjectName()}";
        fxData = Resources.Load<FxData>(path);
    }
}
