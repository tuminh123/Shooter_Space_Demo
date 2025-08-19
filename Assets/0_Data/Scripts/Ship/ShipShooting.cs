using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShipShooting : ObjectShoot<ShipCtrl>
{
    [SerializeField] private int count = 1;
    private void Update()
    {
        time -= Time.deltaTime;
        if (Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            Shooting();
        }
    }

    public void SetCountBullet(int count)
    {
        this.count = count;
    }

    public override void BulletInstance()
    {
        SoundManager.Instance.PlayerSound(SoundType.shot_1);
        SetBulletInstance();
    }

    private void SetBulletInstance()
    {
        for (int i = 0; i < count; i++)
        {
            float spacing = 5;

            PlasmBullet plasmBullet = BulletSpawn.Instance.Spawn(Const.PLASMBULLET, transform.position, Quaternion.identity) as PlasmBullet;
            if (plasmBullet == null) return;

            float offset = (i - (count - 1) / 2f) * spacing;
            plasmBullet.transform.position += new Vector3(offset, 0, 0);
        }
    }

    public override void Shooting()
    {
        if(time < 0)
        {
            BulletInstance();
            time = delayTime;
        }
    }
    protected override void ResetValue()
    {
        base.ResetValue();
        delayTime = 0.5f;
    }
}
