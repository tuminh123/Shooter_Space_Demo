using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyCtrl : ObjectParent<EnemyCtrl>, IObjectPool
{
    [SerializeField] protected EnemyData enemyData;
    [SerializeField] protected EnemyHealth enemyHealth;
    [SerializeField] protected EnemyDamage enemyDamage;

    //get
    public EnemyHealth GetEnemyHealth()
    {
        return enemyHealth;
    }
    public EnemyData GetEnemyData()
    {
        return enemyData;
    }
    public EnemyDamage GetEnemyDamage()
    {
        return enemyDamage;
    }

    public abstract string GetObjectName();

    #region Load component
    protected override void LoadComponent()
    {
        base.LoadComponent();
        LoadEnemyData();
        LoadEnemyHealth();
        LoadEnemyDamage();
    }

    private void LoadEnemyDamage()
    {
        if(enemyDamage != null) return;
        enemyDamage = GetComponentInChildren<EnemyDamage>();
    }

    private void LoadEnemyHealth()
    {
        if(enemyHealth != null) return;
        enemyHealth = GetComponentInChildren<EnemyHealth>();    
    }

    private void LoadEnemyData()
    {
        if (enemyData != null) return;
        string path = Const.ENEMY + "/" + GetObjectName();
        enemyData = Resources.Load<EnemyData>(path);
    }
    #endregion
}
