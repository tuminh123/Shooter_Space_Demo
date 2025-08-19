using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeSpawn : DeSpawnByTime<EnemyCtrl>
{
    private Transform shipCtrl;

    protected override void Start()
    {
        base.Start();
        shipCtrl = GameObject.FindGameObjectWithTag("Player").transform;
        parent.GetEnemyHealth().OnDeadEvent += EnemyDead;
        parent.GetEnemyDamage().OnDamage += EnemyDead; 
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        parent.GetEnemyHealth().OnDeadEvent -= EnemyDead;
        parent.GetEnemyDamage().OnDamage -= EnemyDead;
    }
    public void EnemyDead()
    {
        ShipCtrl ship = shipCtrl.GetComponent<ShipCtrl>();
        if(ship == null) return;
        ship.ShipStat.GetLevelSystem().AddExp(50);

        FxSpawn.Instance.Spawn(Const.EXPLOSIONFX, transform.position, Quaternion.identity);
        SoundManager.Instance.PlayerSound(SoundType.explosion);

        DoDeSpawn();
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        durationTime = 50f;
    }
}
