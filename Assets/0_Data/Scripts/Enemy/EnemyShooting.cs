using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooting : ObjectShoot<EnemyCtrl>
{
    #region Test
    /*protected override void Start()
    {
        base.Start();
        StartCoroutine(nameof(ShootingLoop));
    }
   
    protected IEnumerator ShootingLoop()
    {
        while (true)
        {
            Debug.Log("Shooting");
            yield return new WaitForSeconds(delayTime);
            Shooting();
        }
    }
*/
    #endregion

    private void Update()
    {
        time -= Time.deltaTime;
        Shooting();
    }

    public override void BulletInstance()
    {
        BulletSpawn.Instance.Spawn(Const.BEEBULLET, transform.position, Quaternion.identity);
    }

    public override void Shooting()
    {
        if (time > 0) return;
        BulletInstance();
        time = delayTime;
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        delayTime = 8f;
    }
}
