using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Bullet",menuName ="Data/Bullet")]
public class BulletData : ObjectData<BulletCtrl>
{
    public float speed;
    public float damage;

}
