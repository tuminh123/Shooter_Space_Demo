using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BulletCtrl : MonoClassBase, IObjectPool
{
    [SerializeField] protected BulletData bulletData;
    [SerializeField] protected BulletDamage bulletDamage;

    //get
    public BulletDamage GetBulletDamage()
    {
        return bulletDamage;
    }
    public BulletData GetBulletData()
    {
        return bulletData;
    }
    public abstract string GetObjectName();

    #region Load Component
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadBulletData();
        LoadBulletDamage();
    }

    private void LoadBulletDamage()
    {
        if(bulletDamage != null) return;
        bulletDamage = GetComponentInChildren<BulletDamage>();
    }

    private void LoadBulletData()
    {
        if (bulletData != null) return;
        string path = Const.BULLET+"/"+GetObjectName();
        bulletData = Resources.Load<BulletData>(path);
    }
    #endregion
}
